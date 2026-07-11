using Examen.API.Entities;
namespace Examen.API.Calculos
{
    public class CalculosInventory : InventoryEntity
    {
        public CalculosInventory()
        {
            decimal Utilidad = 0.00m;
            decimal Margen = 0.00m;
            decimal ValorInventario = 0.00m;
            decimal ValorTotalInventario = 0.00m;
            // decimal MayorMargen = 0;

            for(int i = 0 ; i <= 5 ; i++ )
            {
                Utilidad = PrecioDeVenta - PrecioDeCompra;
                Margen = (Utilidad / PrecioDeCompra) * 100m;
                ValorInventario = PrecioDeVenta * CantidadInventario;
                ValorTotalInventario += ValorInventario;
            }
            
        }
            
    }
}