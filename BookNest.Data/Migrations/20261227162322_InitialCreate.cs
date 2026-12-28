using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace BookNest.Data.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Genres",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Genres", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Users",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Username = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: false),
                    PasswordHash = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Users", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Books",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Title = table.Column<string>(type: "nvarchar(160)", maxLength: 160, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: false),
                    GenreId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Books", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Books_Genres_GenreId",
                        column: x => x.GenreId,
                        principalTable: "Genres",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ReadingEntries",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<int>(type: "int", nullable: false),
                    BookId = table.Column<int>(type: "int", nullable: false),
                    Status = table.Column<string>(type: "nvarchar(24)", maxLength: 24, nullable: false),
                    Notes = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ReadingEntries", x => x.Id);
                    table.CheckConstraint("CK_ReadingEntries_Status", "[Status] IN (N'To Read', N'Reading', N'Read')");
                    table.ForeignKey(
                        name: "FK_ReadingEntries_Books_BookId",
                        column: x => x.BookId,
                        principalTable: "Books",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ReadingEntries_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "Genres",
                columns: new[] { "Id", "Name" },
                values: new object[,]
                {
                    { 1, "Adventure" },
                    { 2, "Science Fiction" },
                    { 3, "Classics" }
                });

            migrationBuilder.InsertData(
                table: "Books",
                columns: new[] { "Id", "Description", "GenreId", "Title" },
                values: new object[,]
                {
                    { 1, "An adventure novel about a voyage to an island hiding buried treasure.", 1, "Treasure Island" },
                    { 2, "A story of survival and life alone on a remote island.", 1, "Robinson Crusoe" },
                    { 3, "An adventure novel about wrongful imprisonment, escape, and revenge.", 1, "The Count of Monte Cristo" },
                    { 4, "A voyage aboard the Nautilus through the depths of the oceans.", 1, "Twenty Thousand Leagues Under the Sea" },
                    { 5, "A science fiction novel about a Martian invasion of Earth.", 2, "The War of the Worlds" },
                    { 6, "An inventor travels far into the future in a time machine.", 2, "The Time Machine" },
                    { 7, "A comic series of space adventures across the galaxy.", 2, "The Hitchhiker's Guide to the Galaxy" },
                    { 8, "A classic novel about a scientist and the living being he creates.", 2, "Frankenstein" },
                    { 9, "A fable about a journey, friendship, and responsibility.", 3, "The Little Prince" },
                    { 10, "A novel about life in a Bulgarian village before the April Uprising.", 3, "Under the Yoke" },
                    { 11, "A classic tale of the wandering knight Don Quixote.", 3, "Don Quixote" },
                    { 12, "A novel about family, social expectations, and relationships.", 3, "Pride and Prejudice" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Books_GenreId_Title",
                table: "Books",
                columns: new[] { "GenreId", "Title" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Genres_Name",
                table: "Genres",
                column: "Name",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ReadingEntries_BookId",
                table: "ReadingEntries",
                column: "BookId");

            migrationBuilder.CreateIndex(
                name: "IX_ReadingEntries_UserId",
                table: "ReadingEntries",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_Users_Username",
                table: "Users",
                column: "Username",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ReadingEntries");

            migrationBuilder.DropTable(
                name: "Books");

            migrationBuilder.DropTable(
                name: "Users");

            migrationBuilder.DropTable(
                name: "Genres");
        }
    }
}
