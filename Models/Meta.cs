using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Intento3.Models
{
    public class Meta
    {
        public string? Nombre { get; set; }
        public string? Descripcion { get; set; }
        public string? ImagenPath { get; set; } // Opcional: ruta de la imagen
        public bool EstaCumplida { get; set; } // Para saber si ya se logró

    }
}
