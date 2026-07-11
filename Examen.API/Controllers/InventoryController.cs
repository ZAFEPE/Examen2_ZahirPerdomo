using Microsoft.AspNetCore.Mvc;
using Examen.API.Entities;


namespace Examen.API.Controllers
{
    [ApiController]
    [Route("api/inventario")]
    public class InventoryController : ControllerBase
    {
        private static readonly List<InventoryEntity> _inventory = new List<InventoryEntity>
        {
            new InventoryEntity { Id = 1 ,Nombre = "Destornillador", PrecioDeCompra = 80.00m, PrecioDeVenta = 100.00m, CantidadInventario = 10,
            Utilidad = 0.00m,Margen = 0.00m,ValorInventario = 0.00m, ValorTotalInventario = 0.00m},
            new InventoryEntity { Id = 2 ,Nombre = "Cinta metrica", PrecioDeCompra = 120.00m, PrecioDeVenta = 150.00m, CantidadInventario = 10},
            new InventoryEntity { Id = 3 ,Nombre = "Martillo", PrecioDeCompra = 150.00m, PrecioDeVenta = 190.00m, CantidadInventario = 9},
            new InventoryEntity { Id = 4 ,Nombre = "Escuadra", PrecioDeCompra = 100.00m, PrecioDeVenta = 120.00m, CantidadInventario = 8},
            new InventoryEntity { Id = 5 ,Nombre = "Taladro", PrecioDeCompra = 1200.00m, PrecioDeVenta = 1500.00m, CantidadInventario = 12}
            
        };

        [HttpGet]
        public IActionResult GetAll()
        {
            return Ok(_inventory);
        }

        [HttpPost]
        public IActionResult Post([FromBody]InventoryEntity inventario)
        {
            _inventory.Add(inventario);
            decimal Utilidad = 0.00m;
            decimal Margen = 0.00m;
            decimal ValorInventario = 0.00m;
            decimal ValorTotalInventario = 0.00m;
            // decimal MayorMargen = 0;

            for(int i = inventario.Id ; i <= 5 ; i++ )
            {
                Utilidad = inventario.PrecioDeVenta - inventario.PrecioDeCompra;
                Margen = (Utilidad / inventario.PrecioDeCompra) * 100m;
                ValorInventario = inventario.PrecioDeVenta * inventario.CantidadInventario;
                ValorTotalInventario += ValorInventario;
            }
            Console.WriteLine($"Inventario agregado: {inventario.Nombre}, {Utilidad}, {ValorInventario}, {ValorTotalInventario}");
            return Ok("INVENTARIO CREADO");
        }
        
    }
}