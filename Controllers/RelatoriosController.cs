using ElfaGestao.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using ClosedXML.Excel;
using System.Data;

namespace ElfaGestao.Controllers
{
    public class RelatoriosController : Controller
    {
        private readonly string _connection = "Server=localhost;Database=ELFA_GESTAO;Trusted_Connection=True;TrustServerCertificate=True";

        public IActionResult Projetos(int? clienteId, int? status, int? projetoId)
        {
            var vm = new RelatorioProjetoViewModel
            {
                Clientes = GetClientes(),
                Projetos = GetProjetos(clienteId),
                Resultado = GetRelatorio(clienteId, status, projetoId)
            };

            ViewBag.ClienteId = clienteId;
            ViewBag.Status = status;
            ViewBag.ProjetoId = projetoId;

            return View(vm);
        }

        private List<Cliente> GetClientes()
        {
            var lista = new List<Cliente>();
            using var con = new SqlConnection(_connection);
            con.Open();
            using var cmd = new SqlCommand("SELECT CLI_ID, CLI_NOME FROM CLIENTE ORDER BY CLI_NOME", con);
            using var dr = cmd.ExecuteReader();
            while (dr.Read())
                lista.Add(new Cliente { CLI_ID = (int)dr["CLI_ID"], CLI_NOME = dr["CLI_NOME"].ToString()! });
            return lista;
        }

        private List<Projeto> GetProjetos(int? clienteId)
        {
            var lista = new List<Projeto>();
            using var con = new SqlConnection(_connection);
            con.Open();

            var sql = "SELECT PRJ_ID, PRJ_NOME FROM PROJETO WHERE (@cli IS NULL OR CLI_ID=@cli) ORDER BY PRJ_NOME";
            using var cmd = new SqlCommand(sql, con);
            cmd.Parameters.AddWithValue("@cli", (object?)clienteId ?? DBNull.Value);

            using var dr = cmd.ExecuteReader();
            while (dr.Read())
                lista.Add(new Projeto { PRJ_ID = (int)dr["PRJ_ID"], PRJ_NOME = dr["PRJ_NOME"].ToString()! });

            return lista;
        }

        private List<Projeto> GetRelatorio(int? clienteId, int? status, int? projetoId)
        {
            var lista = new List<Projeto>();
            using var con = new SqlConnection(_connection);
            con.Open();

            var sql = @"
                SELECT P.*, C.CLI_NOME
                FROM PROJETO P
                INNER JOIN CLIENTE C ON P.CLI_ID = C.CLI_ID
                WHERE (@cli IS NULL OR P.CLI_ID = @cli)
                  AND (@status IS NULL OR P.PROJ_STATUS = @status)
                  AND (@proj IS NULL OR P.PRJ_ID = @proj)
                ORDER BY C.CLI_NOME, P.PRJ_NOME";

            using var cmd = new SqlCommand(sql, con);
            cmd.Parameters.AddWithValue("@cli", (object?)clienteId ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@status", (object?)status ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@proj", (object?)projetoId ?? DBNull.Value);

            using var dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                lista.Add(new Projeto
                {
                    PRJ_ID = (int)dr["PRJ_ID"],
                    PRJ_NOME = dr["PRJ_NOME"].ToString()!,
                    PRJ_DESCRICAO = dr["PRJ_DESCRICAO"].ToString(),
                    PRJ_CONTRATO = dr["PRJ_CONTRATO"].ToString(),
                    PRJ_DATA_INICIO = dr["PRJ_DATA_INICIO"] as DateTime?,
                    PRJ_DATA_TERMINO = dr["PRJ_DATA_TERMINO"] as DateTime?,
                    PRJ_RESPONSAVEL = dr["PRJ_RESPONSAVEL"].ToString(),
                    PRJ_RST = dr["PRJ_RST"].ToString(),
                    PRJ_PACOTE = dr["PRJ_PACOTE"].ToString(),
                    PROJ_STATUS = (int)dr["PROJ_STATUS"],
                    PROJ_ENCERRADO = (bool)dr["PROJ_ENCERRADO"],
                    Cliente = new Cliente { CLI_NOME = dr["CLI_NOME"].ToString()! }
                });
            }
            return lista;
        }

        [HttpGet]
        public IActionResult ExportarExcel(int? clienteId, int? status, int? projetoId)
        {
            var dados = GetRelatorio(clienteId, status, projetoId);
            using var wb = new XLWorkbook();
            var ws = wb.Worksheets.Add("Relatório de Projetos");
            ws.Cell(1, 1).InsertTable(dados);
            using var stream = new MemoryStream();
            wb.SaveAs(stream);
            var content = stream.ToArray();

            return File(content,
                        "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                        "RelatorioProjetos.xlsx");
        }
    }
}