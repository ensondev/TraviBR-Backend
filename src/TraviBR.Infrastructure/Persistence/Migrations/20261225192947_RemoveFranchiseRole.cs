using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TraviBR.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class RemoveFranchiseRole : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropCheckConstraint(
                name: "CK_Roles_Name",
                table: "Roles");

            migrationBuilder.DeleteData(
                table: "Roles",
                keyColumn: "IdRole",
                keyValue: 1);

            migrationBuilder.AddCheckConstraint(
                name: "CK_Roles_Name",
                table: "Roles",
                sql: "\"Name\" IN ('Administrator', 'Advisor', 'Intern')");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropCheckConstraint(
                name: "CK_Roles_Name",
                table: "Roles");

            migrationBuilder.InsertData(
                table: "Roles",
                columns: new[] { "IdRole", "Name" },
                values: new object[] { 1, "Franchise" });

            migrationBuilder.AddCheckConstraint(
                name: "CK_Roles_Name",
                table: "Roles",
                sql: "\"Name\" IN ('Franchise', 'Administrator', 'Advisor', 'Intern')");
        }
    }
}
