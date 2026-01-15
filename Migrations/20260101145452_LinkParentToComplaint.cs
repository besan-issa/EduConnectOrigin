using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EduConnectOrigin.Migrations
{
    /// <inheritdoc />
    public partial class LinkParentToComplaint : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "ParentId",
                table: "Complaints",
                type: "nvarchar(450)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.CreateIndex(
                name: "IX_Complaints_ParentId",
                table: "Complaints",
                column: "ParentId");

            migrationBuilder.AddForeignKey(
                name: "FK_Complaints_AspNetUsers_ParentId",
                table: "Complaints",
                column: "ParentId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Complaints_AspNetUsers_ParentId",
                table: "Complaints");

            migrationBuilder.DropIndex(
                name: "IX_Complaints_ParentId",
                table: "Complaints");

            migrationBuilder.DropColumn(
                name: "ParentId",
                table: "Complaints");
        }
    }
}
