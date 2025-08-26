using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace PetClinic.Models
{
    public class Consulta
    {
        public int IdConsulta { get; set; }
        public int IdCachorro { get; set; }
        public DateTime DataConsulta { get; set; }
    }
}
