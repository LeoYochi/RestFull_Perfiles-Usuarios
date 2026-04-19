using System;

namespace Api_Services_Rest.Models.Dto
{
    public class UsuarioRolesDto
    {
        public int Id { get; set; }
        public int IdUsuario { get; set; }
        public int IdRol { get; set; }
        public string Username { get; set; }
        public string StrRol { get; set; }
    }
}