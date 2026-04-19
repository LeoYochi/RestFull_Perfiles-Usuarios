using Api_Services_Rest.Models.Dto;
using System;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using System.Web.Http.Cors;

namespace Api_Services_Rest.Controllers.V1
{
    [RoutePrefix("api/v1/Auth")]
    [EnableCors(origins: "*", headers: "*", methods: "*")]
    public class AuthController : ApiController
    {
        [HttpPost]
        [Route("login")]
        public IHttpActionResult Login([FromBody] LoginDto loginDto)
        {
            try
            {
                if (string.IsNullOrEmpty(loginDto.Username) || string.IsNullOrEmpty(loginDto.Password))
                {
                    return BadRequest("Usuario y contraseña son requeridos");
                }

                using (var db = new Api_Services_rest.Dmain.Models.productosDBEntities())
                {
                    var usuario = db.usuarios.FirstOrDefault(u => u.username == loginDto.Username);

                    if (usuario == null)
                    {
                        return Unauthorized();
                    }

                    if (usuario.password != loginDto.Password)
                    {
                        return Unauthorized();
                    }

                    if (usuario.suspendido != null && usuario.suspendido == true)
                    {
                        return BadRequest("Usuario suspendido");
                    }

                    var roles = db.UsuarioRoles
                        .Where(ur => ur.idUsuario == usuario.id)
                        .Select(ur => ur.roles.strValor)
                        .ToList();

                    var response = new LoginResponseDto
                    {
                        Id = usuario.id,
                        Username = usuario.username,
                        Message = "Login exitoso",
                        Roles = roles
                    };

                    return Ok(response);
                }
            }
            catch (Exception ex)
            {
                return InternalServerError(ex);
            }
        }
    }
}