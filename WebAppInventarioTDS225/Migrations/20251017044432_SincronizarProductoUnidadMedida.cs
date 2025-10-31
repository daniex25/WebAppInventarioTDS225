using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WebAppInventarioTDS225.Migrations
{
    /// <inheritdoc />
    public partial class SincronizarProductoUnidadMedida : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)   
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Producto_UnidadMedida_IdUnidadMedidad",
                table: "Producto");

            migrationBuilder.RenameColumn(
                name: "IdUnidadMedidad",
                table: "Producto",
                newName: "IdUnidadMedida");

            migrationBuilder.RenameIndex(
                name: "IX_Producto_IdUnidadMedidad",
                table: "Producto",
                newName: "IX_Producto_IdUnidadMedida");

            migrationBuilder.AddForeignKey(
                name: "FK_Producto_UnidadMedida_IdUnidadMedida",
                table: "Producto",
                column: "IdUnidadMedida",
                principalTable: "UnidadMedida",
                principalColumn: "IdUnidadMedida",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Producto_UnidadMedida_IdUnidadMedida",
                table: "Producto");

            migrationBuilder.RenameColumn(
                name: "IdUnidadMedida",
                table: "Producto",
                newName: "IdUnidadMedidad");

            migrationBuilder.RenameIndex(
                name: "IX_Producto_IdUnidadMedida",
                table: "Producto",
                newName: "IX_Producto_IdUnidadMedidad");

            migrationBuilder.AddForeignKey(
                name: "FK_Producto_UnidadMedida_IdUnidadMedidad",
                table: "Producto",
                column: "IdUnidadMedidad",
                principalTable: "UnidadMedida",
                principalColumn: "IdUnidadMedida",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
