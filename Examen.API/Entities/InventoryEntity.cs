
namespace Examen.API.Entities
{
    public class InventoryEntity
    {
        public int Id { get; set; }
        public string? Nombre { get; set; }
        public decimal PrecioDeCompra { get; set; }
        public decimal PrecioDeVenta { get; set; }
        public decimal Utilidad { get; set; }
        public decimal Margen { get; set; }
        public decimal ValorInventario { get; set; }
        public decimal ValorTotalInventario { get; set; }
        public int CantidadInventario { get; set; }
    }
}