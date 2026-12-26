using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TuyenSinhOnline.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddRoundToApplication : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Applications_CandidateId_MajorId",
                table: "Applications");

            migrationBuilder.DropIndex(
                name: "IX_Applications_CandidateId_Priority",
                table: "Applications");

            migrationBuilder.AddColumn<int>(
                name: "AdmissionRoundId",
                table: "Applications",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_Applications_AdmissionRoundId",
                table: "Applications",
                column: "AdmissionRoundId");

            migrationBuilder.CreateIndex(
                name: "IX_Applications_CandidateId_AdmissionRoundId_MajorId",
                table: "Applications",
                columns: new[] { "CandidateId", "AdmissionRoundId", "MajorId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Applications_CandidateId_AdmissionRoundId_Priority",
                table: "Applications",
                columns: new[] { "CandidateId", "AdmissionRoundId", "Priority" },
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_Applications_AdmissionRounds_AdmissionRoundId",
                table: "Applications",
                column: "AdmissionRoundId",
                principalTable: "AdmissionRounds",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Applications_AdmissionRounds_AdmissionRoundId",
                table: "Applications");

            migrationBuilder.DropIndex(
                name: "IX_Applications_AdmissionRoundId",
                table: "Applications");

            migrationBuilder.DropIndex(
                name: "IX_Applications_CandidateId_AdmissionRoundId_MajorId",
                table: "Applications");

            migrationBuilder.DropIndex(
                name: "IX_Applications_CandidateId_AdmissionRoundId_Priority",
                table: "Applications");

            migrationBuilder.DropColumn(
                name: "AdmissionRoundId",
                table: "Applications");

            migrationBuilder.CreateIndex(
                name: "IX_Applications_CandidateId_MajorId",
                table: "Applications",
                columns: new[] { "CandidateId", "MajorId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Applications_CandidateId_Priority",
                table: "Applications",
                columns: new[] { "CandidateId", "Priority" },
                unique: true);
        }
    }
}
