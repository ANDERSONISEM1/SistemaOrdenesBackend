using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using BackendAPI.Data;
using BackendAPI.Models;

namespace BackendAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class OrdenesController : ControllerBase
    {
        private readonly AppDbContext _context;

        public OrdenesController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Orden>>> GetOrdenes()
        {
            return await _context.Ordenes
                .Include(o => o.Cliente)
                .Include(o => o.Detalles)
                .ThenInclude(d => d.Producto)
                .ToListAsync();
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Orden>> GetOrden(int id)
        {
            var orden = await _context.Ordenes
                .Include(o => o.Cliente)
                .Include(o => o.Detalles)
                .ThenInclude(d => d.Producto)
                .FirstOrDefaultAsync(o => o.Id == id);

            if (orden == null) return NotFound();
            return orden;
        }

        [HttpPost]
        public async Task<ActionResult<Orden>> PostOrden([FromBody] Orden orden)
        {
            try
            {
                // 👤 Guardar cliente si es nuevo
                if (orden.Cliente != null)
                {
                    if (orden.Cliente.Id == 0)
                    {
                        _context.Clientes.Add(orden.Cliente);
                        await _context.SaveChangesAsync();
                    }

                    orden.ClienteId = orden.Cliente.Id;
                    orden.Cliente = null; // evitar conflicto de tracking
                }

                // 🔗 Vincular detalles con la orden
                foreach (var d in orden.Detalles)
                {
                    d.Orden = orden;
                    if (d.Subtotal <= 0)
                        d.Subtotal = d.Cantidad * d.PrecioUnitario;
                }

                // ✅ Calcular total
                orden.Total = orden.Detalles.Sum(x => x.Subtotal);

                _context.Ordenes.Add(orden);
                await _context.SaveChangesAsync();

                return CreatedAtAction(nameof(GetOrden), new { id = orden.Id }, orden);
            }
            catch (DbUpdateException ex)
            {
                return BadRequest(new
                {
                    error = "Error al guardar en BD",
                    detalle = ex.InnerException?.Message ?? ex.Message,
                    stack = ex.StackTrace
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new
                {
                    error = "Error general",
                    detalle = ex.Message,
                    stack = ex.StackTrace
                });
            }
        }
    }
}
