# --- Build: compile the app using the full .NET SDK ---
FROM mcr.microsoft.com/dotnet/sdk:11.0 AS build
WORKDIR /src

# Copy only the project file first and restore packages. Docker caches this layer,
# so packages are not downloaded again unless the .csproj changes.
COPY Loumisend.Api/Loumisend.Api.csproj Loumisend.Api/
RUN dotnet restore Loumisend.Api/Loumisend.Api.csproj

# Copy the rest of the source and build a release version
COPY Loumisend.Api/ Loumisend.Api/
RUN dotnet publish Loumisend.Api/Loumisend.Api.csproj -c Release -o /app/publish --no-restore

# --- Runtime: a small image containing only what is needed to run the app ---
FROM mcr.microsoft.com/dotnet/aspnet:11.0 AS runtime
WORKDIR /app

# Folder for the database, uploads and chunks. Owned by the non-root user "app".
RUN mkdir -p /data/uploads /data/chunks && chown -R app:app /data

COPY --from=build /app/publish .

# Do not run as root
USER app

EXPOSE 8080
ENTRYPOINT ["dotnet", "Loumisend.Api.dll"]