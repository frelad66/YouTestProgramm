using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace YouTestApp.Migrations
{
    /// <inheritdoc />
    public partial class AddResultTextColumns : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Только добавление новых колонок в существующую таблицу
            migrationBuilder.AddColumn<string>(
                name: "ResultDescription",
                table: "UserResults",
                type: "TEXT",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ResultRecommendations",
                table: "UserResults",
                type: "TEXT",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ResultDescription",
                table: "UserResults");

            migrationBuilder.DropColumn(
                name: "ResultRecommendations",
                table: "UserResults");
        }
    }
}