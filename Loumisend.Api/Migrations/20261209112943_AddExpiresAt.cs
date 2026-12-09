using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Loumisend.Api.Migrations;

/// <inheritdoc />
public partial class _20261209112943_AddExpiresAt : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<DateTime>(
            name: "ExpiresAt",
            table: "StoredFiles",
            type: "TEXT",
            nullable: false,
            defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn(
            name: "ExpiresAt",
            table: "StoredFiles");
    }
}
