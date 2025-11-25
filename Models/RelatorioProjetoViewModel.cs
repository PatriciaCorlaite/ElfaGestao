using System.Collections.Generic;

namespace ElfaGestao.Models
{
    public class RelatorioProjetoViewModel
    {
        public int? ClienteId { get; set; }
        public int? Status { get; set; }
        public int? ProjetoId { get; set; }

        public List<Cliente> Clientes { get; set; }
        public List<Projeto> Projetos { get; set; }
        public List<Projeto> Resultado { get; set; }
    }
}