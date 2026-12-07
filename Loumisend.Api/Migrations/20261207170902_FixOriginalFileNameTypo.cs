using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Loumisend.Api.Migrations;

/// <inheritdoc />
public partial class _20261207170902_FixOriginalFileNameTypo : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.RenameColumn(
            name: "OrginalFileName",
            table: "StoredFiles",
            newName: "OriginalFileName");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.RenameColumn(
            name: "OriginalFileName",
            table: "StoredFiles",
            newName: "OrginalFileName");
    }
}
