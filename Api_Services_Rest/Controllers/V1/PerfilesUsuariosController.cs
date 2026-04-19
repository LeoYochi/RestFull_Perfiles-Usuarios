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
    [RoutePrefix("api/v1/PerfilesUsuarios")]
    [EnableCors(origins: "*", headers: "*", methods: "*")]
    public class PerfilesUsuariosController : ApiController
    {
        private Api_Services_Rest.Services.Perfiles.PerfilUsuarioServices _perfilUsuarioServices;

        public PerfilesUsuariosController()
        {
            _perfilUsuarioServices = new Services.Perfiles.PerfilUsuarioServices();
        }


        [HttpGet]
        [Route("All")]
        public IHttpActionResult GetAllPerfilesUsuarios()
        {
            var perfilesUsuarios = AutoMapperConfig.Mapper.Map<List<PerfilUsuarioDto>>(_perfilUsuarioServices.GetAllPerfilesUsuario());
            return Json(perfilesUsuarios);
        }


        [HttpGet]
        [Route("{id:int}")]
        public IHttpActionResult GetPerfilUsuarioById(int id)
        {
            var perfilUsuario = AutoMapperConfig.Mapper.Map<PerfilUsuarioDto>(_perfilUsuarioServices.GetPerfilesUsuarioById(id));
            return Json(perfilUsuario);
        }

        [HttpPost]
        [Route("")]
        public IHttpActionResult Create([FromBody] PerfilUsuarioDto perfilDto)
        {
            try
            {
                var perfil = new Api_Services_rest.Dmain.Models.perfilUsuario();
                perfil.nombre = perfilDto.Nombre;
                perfil.apellidoPaterno = perfilDto.ApellidoPaterno;
                perfil.apellidoMaterno = perfilDto.ApellidoMaterno;
                perfil.fechaNacimiento = perfilDto.FechaNacimiento;
                perfil.rfc = perfilDto.Rfc;
                perfil.idUsuario = perfilDto.IdUsuario;

                DireccionDto dirDto = perfilDto.Direccion;
                TelefonosDto telDto = perfilDto.Telefono;

                var result = _perfilUsuarioServices.CreatePerfilUsuario(perfil, dirDto, telDto);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return InternalServerError(ex);
            }
        }

        [HttpPut]
        [Route("{id:int}")]
        public IHttpActionResult Update(int id, [FromBody] PerfilUsuarioDto perfilDto)
        {
            try
            {
                var perfil = new Api_Services_rest.Dmain.Models.perfilUsuario();
                perfil.nombre = perfilDto.Nombre;
                perfil.apellidoPaterno = perfilDto.ApellidoPaterno;
                perfil.apellidoMaterno = perfilDto.ApellidoMaterno;
                perfil.fechaNacimiento = perfilDto.FechaNacimiento;
                perfil.rfc = perfilDto.Rfc;
                perfil.idUsuario = perfilDto.IdUsuario;

                DireccionDto dirDto = perfilDto.Direccion;
                TelefonosDto telDto = perfilDto.Telefono;

                var result = _perfilUsuarioServices.UpdatePerfilUsuario(id, perfil, dirDto, telDto);
                return Ok(result);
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
                var result = _perfilUsuarioServices.DeletePerfilUsuario(id);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return InternalServerError(ex);
            }
        }

    }
}
