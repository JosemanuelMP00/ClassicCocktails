using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace ClassicCocktails.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class initMigration : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "bases",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    name = table.Column<string>(type: "text", nullable: false),
                    description = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_bases", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "categories",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    name = table.Column<string>(type: "text", nullable: false),
                    sort_order = table.Column<short>(type: "smallint", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_categories", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "families",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    name = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_families", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "garnishes",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    name = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_garnishes", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "glasses",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    name = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_glasses", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "techniques",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    name = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_techniques", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "ingredients",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    name = table.Column<string>(type: "text", nullable: false),
                    category_id = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_ingredients", x => x.id);
                    table.ForeignKey(
                        name: "fk_ingredients_categories_category_id",
                        column: x => x.category_id,
                        principalTable: "categories",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "cocktails",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    name = table.Column<string>(type: "text", nullable: false),
                    is_served_on_ice = table.Column<bool>(type: "boolean", nullable: false),
                    is_chilean = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                    service_note = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    history = table.Column<string>(type: "text", nullable: true),
                    family_id = table.Column<int>(type: "integer", nullable: false),
                    glass_id = table.Column<int>(type: "integer", nullable: false),
                    technique_id = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_cocktails", x => x.id);
                    table.ForeignKey(
                        name: "fk_cocktails_families_family_id",
                        column: x => x.family_id,
                        principalTable: "families",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_cocktails_glasses_glass_id",
                        column: x => x.glass_id,
                        principalTable: "glasses",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_cocktails_techniques_technique_id",
                        column: x => x.technique_id,
                        principalTable: "techniques",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "base_ingredients",
                columns: table => new
                {
                    base_id = table.Column<int>(type: "integer", nullable: false),
                    ingredient_id = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_base_ingredients", x => new { x.base_id, x.ingredient_id });
                    table.ForeignKey(
                        name: "fk_base_ingredients_bases_base_id",
                        column: x => x.base_id,
                        principalTable: "bases",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "fk_base_ingredients_ingredients_ingredient_id",
                        column: x => x.ingredient_id,
                        principalTable: "ingredients",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "cocktail_garnishes",
                columns: table => new
                {
                    cocktail_id = table.Column<int>(type: "integer", nullable: false),
                    garnish_id = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_cocktail_garnishes", x => new { x.cocktail_id, x.garnish_id });
                    table.ForeignKey(
                        name: "fk_cocktail_garnishes_cocktails_cocktail_id",
                        column: x => x.cocktail_id,
                        principalTable: "cocktails",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "fk_cocktail_garnishes_garnishes_garnish_id",
                        column: x => x.garnish_id,
                        principalTable: "garnishes",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "cocktail_ingredients",
                columns: table => new
                {
                    cocktail_id = table.Column<int>(type: "integer", nullable: false),
                    ingredient_id = table.Column<int>(type: "integer", nullable: false),
                    amount = table.Column<decimal>(type: "numeric(6,2)", precision: 6, scale: 2, nullable: true),
                    unit = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: true),
                    note = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    is_optional = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                    sort_order = table.Column<short>(type: "smallint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_cocktail_ingredients", x => new { x.cocktail_id, x.ingredient_id });
                    table.ForeignKey(
                        name: "fk_cocktail_ingredients_cocktails_cocktail_id",
                        column: x => x.cocktail_id,
                        principalTable: "cocktails",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "fk_cocktail_ingredients_ingredients_ingredient_id",
                        column: x => x.ingredient_id,
                        principalTable: "ingredients",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "ix_base_ingredients_ingredient_id",
                table: "base_ingredients",
                column: "ingredient_id");

            migrationBuilder.CreateIndex(
                name: "ix_bases_name",
                table: "bases",
                column: "name",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_categories_name",
                table: "categories",
                column: "name",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_cocktail_garnishes_garnish_id",
                table: "cocktail_garnishes",
                column: "garnish_id");

            migrationBuilder.CreateIndex(
                name: "ix_cocktail_ingredients_ingredient_id",
                table: "cocktail_ingredients",
                column: "ingredient_id");

            migrationBuilder.CreateIndex(
                name: "ix_cocktails_family_id",
                table: "cocktails",
                column: "family_id");

            migrationBuilder.CreateIndex(
                name: "ix_cocktails_glass_id",
                table: "cocktails",
                column: "glass_id");

            migrationBuilder.CreateIndex(
                name: "ix_cocktails_name",
                table: "cocktails",
                column: "name",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_cocktails_technique_id",
                table: "cocktails",
                column: "technique_id");

            migrationBuilder.CreateIndex(
                name: "ix_families_name",
                table: "families",
                column: "name",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_garnishes_name",
                table: "garnishes",
                column: "name",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_glasses_name",
                table: "glasses",
                column: "name",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_ingredients_category_id",
                table: "ingredients",
                column: "category_id");

            migrationBuilder.CreateIndex(
                name: "ix_ingredients_name",
                table: "ingredients",
                column: "name",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_techniques_name",
                table: "techniques",
                column: "name",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "base_ingredients");

            migrationBuilder.DropTable(
                name: "cocktail_garnishes");

            migrationBuilder.DropTable(
                name: "cocktail_ingredients");

            migrationBuilder.DropTable(
                name: "bases");

            migrationBuilder.DropTable(
                name: "garnishes");

            migrationBuilder.DropTable(
                name: "cocktails");

            migrationBuilder.DropTable(
                name: "ingredients");

            migrationBuilder.DropTable(
                name: "families");

            migrationBuilder.DropTable(
                name: "glasses");

            migrationBuilder.DropTable(
                name: "techniques");

            migrationBuilder.DropTable(
                name: "categories");
        }
    }
}
