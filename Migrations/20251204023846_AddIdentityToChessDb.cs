using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace Chess4.Migrations
{
    /// <inheritdoc />
    public partial class AddIdentityToChessDb : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.EnsureSchema(
                name: "chess");

            migrationBuilder.CreateTable(
                name: "AspNetRoles",
                columns: table => new
                {
                    Id = table.Column<string>(type: "text", nullable: false),
                    Name = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: true),
                    NormalizedName = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: true),
                    ConcurrencyStamp = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetRoles", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUsers",
                columns: table => new
                {
                    Id = table.Column<string>(type: "text", nullable: false),
                    UserName = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: true),
                    NormalizedUserName = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: true),
                    Email = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: true),
                    NormalizedEmail = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: true),
                    EmailConfirmed = table.Column<bool>(type: "boolean", nullable: false),
                    PasswordHash = table.Column<string>(type: "text", nullable: true),
                    SecurityStamp = table.Column<string>(type: "text", nullable: true),
                    ConcurrencyStamp = table.Column<string>(type: "text", nullable: true),
                    PhoneNumber = table.Column<string>(type: "text", nullable: true),
                    PhoneNumberConfirmed = table.Column<bool>(type: "boolean", nullable: false),
                    TwoFactorEnabled = table.Column<bool>(type: "boolean", nullable: false),
                    LockoutEnd = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    LockoutEnabled = table.Column<bool>(type: "boolean", nullable: false),
                    AccessFailedCount = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUsers", x => x.Id);
                });

            //migrationBuilder.CreateTable(
            //    name: "player",
            //    schema: "chess",
            //    columns: table => new
            //    {
            //        idplayer = table.Column<int>(type: "integer", nullable: false)
            //            .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
            //        name = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
            //        rating = table.Column<int>(type: "integer", nullable: false),
            //        phonenumber = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: true)
            //    },
            //    constraints: table =>
            //    {
            //        table.PrimaryKey("player_pkey", x => x.idplayer);
            //    });

            //migrationBuilder.CreateTable(
            //    name: "result",
            //    schema: "chess",
            //    columns: table => new
            //    {
            //        idresult = table.Column<int>(type: "integer", nullable: false)
            //            .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
            //        result = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: true)
            //    },
            //    constraints: table =>
            //    {
            //        table.PrimaryKey("result_pkey", x => x.idresult);
            //    });

            //migrationBuilder.CreateTable(
            //    name: "tournament",
            //    schema: "chess",
            //    columns: table => new
            //    {
            //        idtournament = table.Column<int>(type: "integer", nullable: false)
            //            .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
            //        name = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
            //        startdate = table.Column<DateOnly>(type: "date", nullable: false),
            //        enddate = table.Column<DateOnly>(type: "date", nullable: false)
            //    },
            //    constraints: table =>
            //    {
            //        table.PrimaryKey("tournament_pkey", x => x.idtournament);
            //    });

            migrationBuilder.CreateTable(
                name: "TournamentTables",
                columns: table => new
                {
                    IDPlayer = table.Column<int>(type: "integer", nullable: false),
                    Name = table.Column<string>(type: "text", nullable: false),
                    Score = table.Column<int>(type: "integer", nullable: false),
                    Sonnebornberger = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                });

            migrationBuilder.CreateTable(
                name: "AspNetRoleClaims",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    RoleId = table.Column<string>(type: "text", nullable: false),
                    ClaimType = table.Column<string>(type: "text", nullable: true),
                    ClaimValue = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetRoleClaims", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AspNetRoleClaims_AspNetRoles_RoleId",
                        column: x => x.RoleId,
                        principalTable: "AspNetRoles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserClaims",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    UserId = table.Column<string>(type: "text", nullable: false),
                    ClaimType = table.Column<string>(type: "text", nullable: true),
                    ClaimValue = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserClaims", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AspNetUserClaims_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserLogins",
                columns: table => new
                {
                    LoginProvider = table.Column<string>(type: "character varying(128)", maxLength: 128, nullable: false),
                    ProviderKey = table.Column<string>(type: "character varying(128)", maxLength: 128, nullable: false),
                    ProviderDisplayName = table.Column<string>(type: "text", nullable: true),
                    UserId = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserLogins", x => new { x.LoginProvider, x.ProviderKey });
                    table.ForeignKey(
                        name: "FK_AspNetUserLogins_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserRoles",
                columns: table => new
                {
                    UserId = table.Column<string>(type: "text", nullable: false),
                    RoleId = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserRoles", x => new { x.UserId, x.RoleId });
                    table.ForeignKey(
                        name: "FK_AspNetUserRoles_AspNetRoles_RoleId",
                        column: x => x.RoleId,
                        principalTable: "AspNetRoles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_AspNetUserRoles_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserTokens",
                columns: table => new
                {
                    UserId = table.Column<string>(type: "text", nullable: false),
                    LoginProvider = table.Column<string>(type: "character varying(128)", maxLength: 128, nullable: false),
                    Name = table.Column<string>(type: "character varying(128)", maxLength: 128, nullable: false),
                    Value = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserTokens", x => new { x.UserId, x.LoginProvider, x.Name });
                    table.ForeignKey(
                        name: "FK_AspNetUserTokens_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            //migrationBuilder.CreateTable(
            //    name: "playertournament",
            //    schema: "chess",
            //    columns: table => new
            //    {
            //        idplayertournament = table.Column<int>(type: "integer", nullable: false)
            //            .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
            //        idplayer = table.Column<int>(type: "integer", nullable: true),
            //        idtournament = table.Column<int>(type: "integer", nullable: true),
            //        score = table.Column<int>(type: "integer", nullable: true, defaultValue: 0),
            //        sonnebornberger = table.Column<int>(type: "integer", nullable: true, defaultValue: 0)
            //    },
            //    constraints: table =>
            //    {
            //        table.PrimaryKey("playertournament_pkey", x => x.idplayertournament);
            //        table.ForeignKey(
            //            name: "playertournament_idplayer_fkey",
            //            column: x => x.idplayer,
            //            principalSchema: "chess",
            //            principalTable: "player",
            //            principalColumn: "idplayer",
            //            onDelete: ReferentialAction.Cascade);
            //        table.ForeignKey(
            //            name: "playertournament_idtournament_fkey",
            //            column: x => x.idtournament,
            //            principalSchema: "chess",
            //            principalTable: "tournament",
            //            principalColumn: "idtournament",
            //            onDelete: ReferentialAction.Cascade);
            //    });

            //migrationBuilder.CreateTable(
            //    name: "round",
            //    schema: "chess",
            //    columns: table => new
            //    {
            //        idround = table.Column<int>(type: "integer", nullable: false)
            //            .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
            //        idtournament = table.Column<int>(type: "integer", nullable: true)
            //    },
            //    constraints: table =>
            //    {
            //        table.PrimaryKey("round_pkey", x => x.idround);
            //        table.ForeignKey(
            //            name: "round_idtournament_fkey",
            //            column: x => x.idtournament,
            //            principalSchema: "chess",
            //            principalTable: "tournament",
            //            principalColumn: "idtournament",
            //            onDelete: ReferentialAction.Cascade);
            //    });

            //migrationBuilder.CreateTable(
            //    name: "game",
            //    schema: "chess",
            //    columns: table => new
            //    {
            //        idgame = table.Column<int>(type: "integer", nullable: false)
            //            .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
            //        idwhiteplayer = table.Column<int>(type: "integer", nullable: true),
            //        idblackplayer = table.Column<int>(type: "integer", nullable: true),
            //        idresult = table.Column<int>(type: "integer", nullable: true),
            //        idround = table.Column<int>(type: "integer", nullable: true)
            //    },
            //    constraints: table =>
            //    {
            //        table.PrimaryKey("game_pkey", x => x.idgame);
            //        table.ForeignKey(
            //            name: "game_idblackplayer_fkey",
            //            column: x => x.idblackplayer,
            //            principalSchema: "chess",
            //            principalTable: "player",
            //            principalColumn: "idplayer");
            //        table.ForeignKey(
            //            name: "game_idresult_fkey",
            //            column: x => x.idresult,
            //            principalSchema: "chess",
            //            principalTable: "result",
            //            principalColumn: "idresult");
            //        table.ForeignKey(
            //            name: "game_idround_fkey",
            //            column: x => x.idround,
            //            principalSchema: "chess",
            //            principalTable: "round",
            //            principalColumn: "idround",
            //            onDelete: ReferentialAction.Cascade);
            //        table.ForeignKey(
            //            name: "game_idwhiteplayer_fkey",
            //            column: x => x.idwhiteplayer,
            //            principalSchema: "chess",
            //            principalTable: "player",
            //            principalColumn: "idplayer");
            //    });

            migrationBuilder.CreateIndex(
                name: "IX_AspNetRoleClaims_RoleId",
                table: "AspNetRoleClaims",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "RoleNameIndex",
                table: "AspNetRoles",
                column: "NormalizedName",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserClaims_UserId",
                table: "AspNetUserClaims",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserLogins_UserId",
                table: "AspNetUserLogins",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserRoles_RoleId",
                table: "AspNetUserRoles",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "EmailIndex",
                table: "AspNetUsers",
                column: "NormalizedEmail");

            migrationBuilder.CreateIndex(
                name: "UserNameIndex",
                table: "AspNetUsers",
                column: "NormalizedUserName",
                unique: true);

        //    migrationBuilder.CreateIndex(
        //        name: "IX_game_idblackplayer",
        //        schema: "chess",
        //        table: "game",
        //        column: "idblackplayer");

        //    migrationBuilder.CreateIndex(
        //        name: "IX_game_idresult",
        //        schema: "chess",
        //        table: "game",
        //        column: "idresult");

        //    migrationBuilder.CreateIndex(
        //        name: "IX_game_idround",
        //        schema: "chess",
        //        table: "game",
        //        column: "idround");

        //    migrationBuilder.CreateIndex(
        //        name: "IX_game_idwhiteplayer",
        //        schema: "chess",
        //        table: "game",
        //        column: "idwhiteplayer");

        //    migrationBuilder.CreateIndex(
        //        name: "IX_playertournament_idtournament",
        //        schema: "chess",
        //        table: "playertournament",
        //        column: "idtournament");

        //    migrationBuilder.CreateIndex(
        //        name: "playertournament_idplayer_idtournament_key",
        //        schema: "chess",
        //        table: "playertournament",
        //        columns: new[] { "idplayer", "idtournament" },
        //        unique: true);

        //    migrationBuilder.CreateIndex(
        //        name: "result_result_key",
        //        schema: "chess",
        //        table: "result",
        //        column: "result",
        //        unique: true);

        //    migrationBuilder.CreateIndex(
        //        name: "IX_round_idtournament",
        //        schema: "chess",
        //        table: "round",
        //        column: "idtournament");

        //    migrationBuilder.CreateIndex(
        //        name: "tournament_name_key",
        //        schema: "chess",
        //        table: "tournament",
        //        column: "name",
        //        unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AspNetRoleClaims");

            migrationBuilder.DropTable(
                name: "AspNetUserClaims");

            migrationBuilder.DropTable(
                name: "AspNetUserLogins");

            migrationBuilder.DropTable(
                name: "AspNetUserRoles");

            migrationBuilder.DropTable(
                name: "AspNetUserTokens");

            //migrationBuilder.DropTable(
            //    name: "game",
            //    schema: "chess");

            //migrationBuilder.DropTable(
            //    name: "playertournament",
            //    schema: "chess");

            migrationBuilder.DropTable(
                name: "TournamentTables");

            migrationBuilder.DropTable(
                name: "AspNetRoles");

            migrationBuilder.DropTable(
                name: "AspNetUsers");

            //migrationBuilder.DropTable(
            //    name: "result",
            //    schema: "chess");

            //migrationBuilder.DropTable(
            //    name: "round",
            //    schema: "chess");

            //migrationBuilder.DropTable(
            //    name: "player",
            //    schema: "chess");

            //migrationBuilder.DropTable(
            //    name: "tournament",
            //    schema: "chess");
        }
    }
}
