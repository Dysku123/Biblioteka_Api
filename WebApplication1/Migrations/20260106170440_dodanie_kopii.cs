using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WebApplication1.Migrations
{
    /// <inheritdoc />
    public partial class dodanie_kopii : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Books_Authors_Authorid",
                table: "Books");

            migrationBuilder.DropForeignKey(
                name: "FK_Copies_Books_BookId",
                table: "Copies");

            migrationBuilder.DropIndex(
                name: "IX_Books_Authorid",
                table: "Books");

            migrationBuilder.DropColumn(
                name: "Authorid",
                table: "Books");

            migrationBuilder.RenameColumn(
                name: "BookId",
                table: "Copies",
                newName: "book_id");

            migrationBuilder.RenameIndex(
                name: "IX_Copies_BookId",
                table: "Copies",
                newName: "IX_Copies_book_id");

            migrationBuilder.CreateIndex(
                name: "IX_Books_author_id",
                table: "Books",
                column: "author_id");

            migrationBuilder.AddForeignKey(
                name: "FK_Books_Authors_author_id",
                table: "Books",
                column: "author_id",
                principalTable: "Authors",
                principalColumn: "id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Copies_Books_book_id",
                table: "Copies",
                column: "book_id",
                principalTable: "Books",
                principalColumn: "id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Books_Authors_author_id",
                table: "Books");

            migrationBuilder.DropForeignKey(
                name: "FK_Copies_Books_book_id",
                table: "Copies");

            migrationBuilder.DropIndex(
                name: "IX_Books_author_id",
                table: "Books");

            migrationBuilder.RenameColumn(
                name: "book_id",
                table: "Copies",
                newName: "BookId");

            migrationBuilder.RenameIndex(
                name: "IX_Copies_book_id",
                table: "Copies",
                newName: "IX_Copies_BookId");

            migrationBuilder.AddColumn<int>(
                name: "Authorid",
                table: "Books",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Books_Authorid",
                table: "Books",
                column: "Authorid");

            migrationBuilder.AddForeignKey(
                name: "FK_Books_Authors_Authorid",
                table: "Books",
                column: "Authorid",
                principalTable: "Authors",
                principalColumn: "id");

            migrationBuilder.AddForeignKey(
                name: "FK_Copies_Books_BookId",
                table: "Copies",
                column: "BookId",
                principalTable: "Books",
                principalColumn: "id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
