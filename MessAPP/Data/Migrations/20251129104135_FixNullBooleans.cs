using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MessAPP.Data.Migrations
{
    /// <inheritdoc />
    public partial class FixNullBooleans : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Discriminator",
                table: "AspNetUsers");

            migrationBuilder.AlterColumn<bool>(
                name: "ForceChangePassword",
                table: "AspNetUsers",
                type: "bit",
                nullable: false,
                defaultValue: false,
                oldClrType: typeof(bool),
                oldType: "bit",
                oldNullable: true);

            migrationBuilder.Sql("UPDATE AspNetUsers SET EmailConfirmed = 0 WHERE EmailConfirmed IS NULL");
            migrationBuilder.Sql("UPDATE AspNetUsers SET PhoneNumberConfirmed = 0 WHERE PhoneNumberConfirmed IS NULL");
            migrationBuilder.Sql("UPDATE AspNetUsers SET TwoFactorEnabled = 0 WHERE TwoFactorEnabled IS NULL");
            migrationBuilder.Sql("UPDATE AspNetUsers SET LockoutEnabled = 0 WHERE LockoutEnabled IS NULL");
        
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<bool>(
                name: "ForceChangePassword",
                table: "AspNetUsers",
                type: "bit",
                nullable: true,
                oldClrType: typeof(bool),
                oldType: "bit");

            migrationBuilder.AddColumn<string>(
                name: "Discriminator",
                table: "AspNetUsers",
                type: "nvarchar(21)",
                maxLength: 21,
                nullable: false,
                defaultValue: "");
        }
    }
}
