using System;

namespace Api_Services_Rest.Models.Dto
{
    public class UsuariosDto
    {
        public int Id { get; set; }
        public string Username { get; set; }
        public string Password { get; set; }
        public bool? Suspendido { get; set; }
    }
}