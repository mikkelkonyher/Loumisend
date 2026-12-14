using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Loumisend.Api.Migrations;

/// <inheritdoc />
public partial class _20261214104341_AddPendingUploads : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "PendingUploads",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "TEXT", nullable: false),
                OriginalFileName = table.Column<string>(type: "TEXT", nullable: false),
                ContentType = table.Column<string>(type: "TEXT", nullable: false),
                TotalSize = table.Column<long>(type: "INTEGER", nullable: false),
                ChunkSize = table.Column<long>(type: "INTEGER", nullable: false),
                TotalChunks = table.Column<int>(type: "INTEGER", nullable: false),
                CreatedAt = table.Column<DateTime>(type: "TEXT", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_PendingUploads", x => x.Id);
            });
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "PendingUploads");
    }
}
