using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TraviBR.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class CreateCompanyUsersTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "CompanyUsers",
                columns: table => new
                {
                    IdCompanyUser = table.Column<Guid>(type: "uuid", nullable: false, defaultValueSql: "gen_random_uuid()"),
                    IdUser = table.Column<Guid>(type: "uuid", nullable: false),
                    IdCompany = table.Column<Guid>(type: "uuid", nullable: false),
                    IdRole = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CompanyUsers", x => x.IdCompanyUser);
                    table.ForeignKey(
                        name: "FK_CompanyUsers_Companies_IdCompany",
                        column: x => x.IdCompany,
                        principalTable: "Companies",
                        principalColumn: "IdCompany",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_CompanyUsers_Roles_IdRole",
                        column: x => x.IdRole,
                        principalTable: "Roles",
                        principalColumn: "IdRole",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_CompanyUsers_Users_IdUser",
                        column: x => x.IdUser,
                        principalTable: "Users",
                        principalColumn: "IdUser",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_CompanyUsers_IdCompany",
                table: "CompanyUsers",
                column: "IdCompany");

            migrationBuilder.CreateIndex(
                name: "IX_CompanyUsers_IdRole",
                table: "CompanyUsers",
                column: "IdRole");

            migrationBuilder.CreateIndex(
                name: "IX_CompanyUsers_IdUser",
                table: "CompanyUsers",
                column: "IdUser",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "CompanyUsers");
        }
    }
}
