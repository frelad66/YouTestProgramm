using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace YouTestApp.Migrations
{
    
    public partial class AddResultTextColumns : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            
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