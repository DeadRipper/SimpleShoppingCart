using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using SimpleShoppingCart.Data;

#nullable disable

namespace SimpleShoppingCart.Migrations
{
    /// <summary>
    /// Passwords are now stored as salted PBKDF2 hashes (about 80 characters), which do not fit nvarchar(50).
    /// Existing plaintext rows keep working and are re-hashed on the user's next successful sign-in.
    /// </summary>
    [DbContext(typeof(SimpleShoppingCartContext))]
    [Migration("20261130130000_WidenPasswordColumn")]
    public partial class WidenPasswordColumn : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "Password",
                table: "LoginModel",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(50)",
                oldMaxLength: 50);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "Password",
                table: "LoginModel",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(200)",
                oldMaxLength: 200);
        }
    }
}
