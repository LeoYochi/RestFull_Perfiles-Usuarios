using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Api_Services_Rest.Models.Dto
{
    public class TelefonosDto
    {
        // referencias
        public int Id { get; set; }
        // referencias
        public string Celular { get; set; }
        // referencias
        public string Casa { get; set; }
        // referencias
        public string Oficina { get; set; }
        // referencias
        public int IdPerfilUsuario { get; set; }

        // referencias
        public PerfilUsuarioDto PerfilUsuarioDto { get; set; }
    }
}