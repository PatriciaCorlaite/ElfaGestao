namespace ElfaGestao.Models
{
    public class Projeto
    {
        public int PRJ_ID { get; set; }
        public int CLI_ID { get; set; }
        public string PRJ_NOME { get; set; }
        public string PRJ_DESCRICAO { get; set; }
        public string PRJ_CONTRATO { get; set; }
        public DateTime? PRJ_DATA_INICIO { get; set; }
        public DateTime? PRJ_DATA_TERMINO { get; set; }
        public string PRJ_RESPONSAVEL { get; set; }
        public string PRJ_RST { get; set; }
        public string PRJ_PACOTE { get; set; }
        public int PROJ_STATUS { get; set; }
        public bool PROJ_ENCERRADO { get; set; }
        public Cliente Cliente { get; set; }
    }
}