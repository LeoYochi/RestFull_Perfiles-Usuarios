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
    [RoutePrefix("api/v1/Usuarios")]
    [EnableCors(origins: "*", headers: "*", methods: "*")]
    public class UsuariosController : ApiController
    {
        [HttpGet]
        [Route("")]
        public IHttpActionResult GetAll()
        {
            try
            {
                using (var db = new Api_Services_rest.Dmain.Models.productosDBEntities())
                {
                    var usuarios = db.usuarios.ToList();
                    var usuariosDto = AutoMapperConfig.Mapper.Map<List<UsuariosDto>>(usuarios);
                    return Json(usuariosDto);
                }
            }
            catch (Exception ex)
            {
                return InternalServerError(ex);
            }
        }

        [HttpGet]
        [Route("{id:int}")]
        public IHttpActionResult GetById(int id)
        {
            try
            {
                using (var db = new Api_Services_rest.Dmain.Models.productosDBEntities())
                {
                    var usuario = db.usuarios.Find(id);
                    if (usuario == null)
                        return NotFound();

                    var usuarioDto = AutoMapperConfig.Mapper.Map<UsuariosDto>(usuario);
                    return Json(usuarioDto);
                }
            }
            catch (Exception ex)
            {
                return InternalServerError(ex);
            }
        }

        [HttpPost]
        [Route("")]
        public IHttpActionResult Create([FromBody] UsuariosDto usuarioDto)
        {
            try
            {
                using (var db = new Api_Services_rest.Dmain.Models.productosDBEntities())
                {
                    var usuario = new Api_Services_rest.Dmain.Models.usuarios();
                    usuario.username = usuarioDto.Username;
                    usuario.password = usuarioDto.Password;
                    usuario.suspendido = false;

                    db.usuarios.Add(usuario);
                    db.SaveChanges();

                    return Ok(usuario.id);
                }
            }
            catch (Exception ex)
            {
                return InternalServerError(ex);
            }
        }

        [HttpPut]
        [Route("{id:int}")]
        public IHttpActionResult Update(int id, [FromBody] UsuariosDto usuarioDto)
        {
            try
            {
                using (var db = new Api_Services_rest.Dmain.Models.productosDBEntities())
                {
                    var usuario = db.usuarios.Find(id);
                    if (usuario == null)
                        return NotFound();

                    usuario.username = usuarioDto.Username;
                    if (!string.IsNullOrEmpty(usuarioDto.Password))
                    {
                        usuario.password = usuarioDto.Password;
                    }
                    if (usuarioDto.Suspendido.HasValue)
                    {
                        usuario.suspendido = usuarioDto.Suspendido;
                    }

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
                    var transaction = db.Database.BeginTransaction();
                    try
                    {
                        var usuario = db.usuarios
                            .Include("perfilUsuario")
                            .Include("UsuarioRoles")
                            .FirstOrDefault(u => u.id == id);

                        if (usuario == null)
                            return NotFound();

                        foreach (var ur in usuario.UsuarioRoles.ToList())
                        {
                            db.UsuarioRoles.Remove(ur);
                        }

                        foreach (var perfil in usuario.perfilUsuario.ToList())
                        {
                            foreach (var dir in perfil.direcciones.ToList())
                            {
                                db.direcciones.Remove(dir);
                            }
                            foreach (var tel in perfil.telefonos.ToList())
                            {
                                db.telefonos.Remove(tel);
                            }
                            db.perfilUsuario.Remove(perfil);
                        }

                        db.usuarios.Remove(usuario);
                        db.SaveChanges();
                        transaction.Commit();

                        return Ok(true);
                    }
                    catch (Exception ex)
                    {
                        transaction.Rollback();
                        return InternalServerError(ex);
                    }
                }
            }
            catch (Exception ex)
            {
                return InternalServerError(ex);
            }
        }
    }
}