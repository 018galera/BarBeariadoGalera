using System;

namespace BarBeariadoGalera.Models
{
    public class Agendamento
    {
        public int Id { get; set; }
        public string NomeCliente { get; set; }
        public string Servico { get; set; }
        public DateTime DataHora { get; set; }
    }
}