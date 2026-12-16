#!/bin/bash
# Loumisend klient: uploader en eller flere filer/mapper og kopierer download-linket.
set -euo pipefail

BASE_URL="${LOUMISEND_URL:-https://localhost:7171}"
KEYCHAIN_SERVICE="loumisend"
MAX_RETRIES=3

notify() {
  osascript -e "display notification \"$2\" with title \"$1\"" >/dev/null 2>&1 || true
}

fail() {
  echo "Fejl: $1" >&2
  notify "Loumisend" "Upload fejlede"
  exit 1
}

json_get() {
  printf '%s' "$1" | plutil -extract "$2" raw -o - -
}

json_escape() {
  printf '%s' "$1" | sed -e 's/\\/\\\\/g' -e 's/"/\\"/g'
}

# curl: vis fejl, fejl på HTTP-fejl. -k kun mod localhost (udviklingscertifikat)
CURL_OPTS=(-sS --fail-with-body)
if [[ "$BASE_URL" == https://localhost* ]]; then
  CURL_OPTS+=(-k)
fi

# API-nøgle fra Keychain (eller miljøvariabel)
API_KEY="${LOUMISEND_API_KEY:-$(security find-generic-password -s "$KEYCHAIN_SERVICE" -w 2>/dev/null || true)}"
[[ -n "$API_KEY" ]] || fail "API-nøgle ikke fundet i Keychain (service: $KEYCHAIN_SERVICE)"

# Input
[[ $# -gt 0 ]] || fail "Ingen filer valgt"
for item in "$@"; do
  [[ -e "$item" ]] || fail "Findes ikke: $item"
done

WORK_DIR=$(mktemp -d)
trap 'rm -rf "$WORK_DIR"' EXIT

# Én fil sendes som den er. Flere filer eller en mappe zippes først.
if [[ $# -eq 1 && -f "$1" ]]; then
  FILE="$1"
  NAME=$(basename "$1")
else
  if [[ $# -eq 1 ]]; then
    NAME="$(basename "$1").zip"
  else
    NAME="Loumisend-$(date +%Y%m%d-%H%M%S).zip"
  fi
  FILE="$WORK_DIR/$NAME"
  echo "Zipper $# element(er) til $NAME..."
  notify "Loumisend" "Zipper $# element(er)..."
  for item in "$@"; do
    (cd "$(dirname "$item")" && zip -r -q -X "$FILE" "$(basename "$item")" -x "*.DS_Store")
  done
fi

SIZE=$(stat -f%z "$FILE")
MIME=$(file --mime-type -b "$FILE")

# 1. Start
echo "Starter upload af $NAME ($SIZE bytes)..."
SIZE_MB=$((SIZE / 1024 / 1024))
notify "Loumisend" "Uploader $NAME ($SIZE_MB MB)..."

START=$(curl "${CURL_OPTS[@]}" -X POST "$BASE_URL/api/uploads" \
  -H "X-Api-Key: $API_KEY" \
  -H "Content-Type: application/json" \
  -d "{\"fileName\":\"$(json_escape "$NAME")\",\"totalSize\":$SIZE,\"contentType\":\"$(json_escape "$MIME")\"}") \
  || fail "Kunne ikke starte upload: $START"

UPLOAD_ID=$(json_get "$START" uploadId)
CHUNK_SIZE=$(json_get "$START" chunkSize)
TOTAL_CHUNKS=$(json_get "$START" totalChunks)

# 2. Del op og send
split -b "$CHUNK_SIZE" -a 4 "$FILE" "$WORK_DIR/part-"
PARTS=("$WORK_DIR"/part-*)
[[ ${#PARTS[@]} -eq $TOTAL_CHUNKS ]] || fail "Forventede $TOTAL_CHUNKS dele, fik ${#PARTS[@]}"

LAST_NOTIFIED=0
for i in "${!PARTS[@]}"; do
  attempt=1
  until curl "${CURL_OPTS[@]}" -o /dev/null \
      -T "${PARTS[$i]}" \
      -H "X-Api-Key: $API_KEY" \
      -H "Content-Type: application/octet-stream" \
      "$BASE_URL/api/uploads/$UPLOAD_ID/chunks/$i"; do
    if (( attempt >= MAX_RETRIES )); then
      fail "Del $i fejlede efter $MAX_RETRIES forsøg"
    fi
    attempt=$((attempt + 1))
    echo "  Del $i fejlede, prøver igen ($attempt/$MAX_RETRIES)..."
    sleep 2
  done

  echo "  Del $((i + 1))/$TOTAL_CHUNKS sendt"
  PERCENT=$(( (i + 1) * 100 / TOTAL_CHUNKS ))
  if (( PERCENT / 25 > LAST_NOTIFIED / 25 )) && (( PERCENT < 100 )); then
    notify "Loumisend" "$NAME: $PERCENT %"
    LAST_NOTIFIED=$PERCENT
  fi
done

# 3. Afslut
echo "Samler filen på serveren..."
COMPLETE=$(curl "${CURL_OPTS[@]}" -X POST "$BASE_URL/api/uploads/$UPLOAD_ID/complete" \
  -H "X-Api-Key: $API_KEY") \
  || fail "Kunne ikke afslutte upload: $COMPLETE"

URL=$(json_get "$COMPLETE" downloadUrl)
printf '%s' "$URL" | pbcopy
echo "Færdig! Link kopieret: $URL"
notify "Loumisend" "Link kopieret: $NAME"