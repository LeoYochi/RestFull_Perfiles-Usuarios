using Api_Services_Rest.Mapper;
using Api_Services_Rest.Models.Dto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using System.Web.Http.Cors;

namespace Api_Services_Rest.Controllers.V1
{
    [RoutePrefix("api/v1/UsuarioRoles")]
    [EnableCors(origins: "*", headers: "*", methods: "*")]
    public class UsuarioRolesController : ApiController
    {
        [HttpGet]
        [Route("")]
        public IHttpActionResult GetAll()
        {
            try
            {
                using (var db = new Api_Services_rest.Dmain.Models.productosDBEntities())
                {
                    var usuarioRoles = db.UsuarioRoles
                        .Include("usuarios")
                        .Include("roles")
                        .ToList();

                    var dtoList = new List<UsuarioRolesDto>();
                    foreach (var ur in usuarioRoles)
                    {
                        dtoList.Add(new UsuarioRolesDto
                        {
                            Id = ur.id,
                            IdUsuario = ur.idUsuario ?? 0,
                            IdRol = ur.idRol ?? 0,
                            Username = ur.usuarios?.username,
                            StrRol = ur.roles?.strValor
                        });
                    }

                    return Json(dtoList);
                }
            }
            catch (Exception ex)
            {
                return InternalServerError(ex);
            }
        }

        [HttpPost]
        [Route("")]
        public IHttpActionResult Create([FromBody] UsuarioRolesDto usuarioRolDto)
        {
            try
            {
                using (var db = new Api_Services_rest.Dmain.Models.productosDBEntities())
                {
                    var usuarioRol = new Api_Services_rest.Dmain.Models.UsuarioRoles();
                    usuarioRol.idUsuario = usuarioRolDto.IdUsuario;
                    usuarioRol.idRol = usuarioRolDto.IdRol;

                    db.UsuarioRoles.Add(usuarioRol);
                    db.SaveChanges();

                    return Ok(true);
                }
            }
            catch (Exception ex)
            {
                return InternalServerError(ex);
            }
        }

        [HttpDelete]
        [Route("{id:int}")]
        public IHttpActionResult Delete(int id)
        {
            try
            {
                using (var db = new Api_Services_rest.Dmain.Models.productosDBEntities())
                {
                    var usuarioRol = db.UsuarioRoles.Find(id);
                    if (usuarioRol == null)
                        return NotFound();

                    db.UsuarioRoles.Remove(usuarioRol);
                    db.SaveChanges();

                    return Ok(true);
                }
            }
            catch (Exception ex)
            {
                return InternalServerError(ex);
            }
        }

        [HttpDelete]
        [Route("usuario/{idUsuario}/rol/{idRol}")]
        public IHttpActionResult DeleteByUsuarioAndRol(int idUsuario, int idRol)
        {
            try
            {
                using (var db = new Api_Services_rest.Dmain.Models.productosDBEntities())
                {
                    var usuarioRol = db.UsuarioRoles.FirstOrDefault(ur => ur.idUsuario == idUsuario && ur.idRol == idRol);
                    if (usuarioRol == null)
                        return NotFound();

                    var rolesCount = db.UsuarioRoles.Count(ur => ur.idUsuario == idUsuario);
                    if (rolesCount <= 1)
                        return BadRequest("No se puede eliminar el último rol del usuario. Debe tener al menos un rol.");

                    db.UsuarioRoles.Remove(usuarioRol);
                    db.SaveChanges();

                    return Ok(true);
                }
            }
            catch (Exception ex)
            {
                return InternalServerError(ex);
            }
        }

        [HttpGet]
        [Route("usuario/{idUsuario}")]
        public IHttpActionResult GetByUsuario(int idUsuario)
        {
            try
            {
                using (var db = new Api_Services_rest.Dmain.Models.productosDBEntities())
                {
                    var usuarioRoles = db.UsuarioRoles
                        .Include("roles")
                        .Where(ur => ur.idUsuario == idUsuario)
                        .ToList();

                    var dtoList = new List<UsuarioRolesDto>();
                    foreach (var ur in usuarioRoles)
                    {
                        dtoList.Add(new UsuarioRolesDto
                        {
                            Id = ur.id,
                            IdUsuario = ur.idUsuario ?? 0,
                            IdRol = ur.idRol ?? 0,
                            StrRol = ur.roles?.strValor
                        });
                    }

                    return Json(dtoList);
                }
            }
            catch (Exception ex)
            {
                return InternalServerError(ex);
            }
        }
    }
}