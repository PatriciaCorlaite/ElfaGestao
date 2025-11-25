using ElfaGestao.Models;
using Microsoft.AspNetCore.Mvc;

namespace ElfaGestao.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RelatoriosApiController : ControllerBase
    {
        private readonly RelatoriosController _relatoriosController = new RelatoriosController();

        [HttpGet("Projetos")]
        public IActionResult GetProjetos(int? clienteId, int? status, int? projetoId)
        {
            // Chamando método privado via reflection
            var method = typeof(RelatoriosController)
                         .GetMethod("GetRelatorio", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)!;
            var resultado = method.Invoke(_relatoriosController, new object?[] { clienteId, status, projetoId }) as List<Projeto>;
            return Ok(resultado);
        }

        [HttpGet("ExportarExcel")]
        public IActionResult ExportarExcel(int? clienteId, int? status, int? projetoId)
        {
            return _relatoriosController.ExportarExcel(clienteId, status, projetoId);
        }
    }
}