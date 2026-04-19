using Api_Services_Rest.Mapper;
using Api_Services_Rest.Models.Dto;
using Api_Services_Rest.Services.Direccion;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using System.Web.Http.Cors;

namespace Api_Services_Rest.Controllers.V1
{
    [RoutePrefix("api/v1/Direcciones")]
    [EnableCors(origins: "*", headers: "*", methods: "*")]
    public class DireccionesController : ApiController
    {
        private DireccionServices _direccionServices;

        public DireccionesController()
        {
            _direccionServices = new DireccionServices();
        }

        [HttpGet]
        [Route("")]
        public IHttpActionResult GetAll()
        {
            var direcciones = AutoMapperConfig.Mapper.Map<List<DireccionDto>>(_direccionServices.GetDirecciones());
            return Json(direcciones);
        }

        [HttpGet]
        [Route("{id:int}")]
        public IHttpActionResult GetDireccionById(int id)
        {
            if (id <= 0)
                return BadRequest("El id debe ser mayor a 0");

            var direccion = AutoMapperConfig.Mapper.Map<DireccionDto>(_direccionServices.GetDireccionById(id));

            if (direccion == null)
                return NotFound();

            return Json(direccion);
        }

        [HttpPost]
        [Route("")]
        public IHttpActionResult Create([FromBody] DireccionDto direccionDto)
        {
            try
            {
                var direccion = new Api_Services_rest.Dmain.Models.direcciones();
                direccion.calle = direccionDto.Calle;
                direccion.colonia = direccionDto.Colonia;
                direccion.NumInterior = direccionDto.NumInterior;
                direccion.NumExterior = direccionDto.NumExterior;
                direccion.Municipio = direccionDto.Municipio;
                direccion.idPerfilUsuario = direccionDto.IdPerfilUsuario;

                var result = _direccionServices.CreateDireccion(direccion);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return InternalServerError(ex);
            }
        }

        [HttpPut]
        [Route("{id:int}")]
        public IHttpActionResult Update(int id, [FromBody] DireccionDto direccionDto)
        {
            try
            {
                var direccion = new Api_Services_rest.Dmain.Models.direcciones();
                direccion.calle = direccionDto.Calle;
                direccion.colonia = direccionDto.Colonia;
                direccion.NumInterior = direccionDto.NumInterior;
                direccion.NumExterior = direccionDto.NumExterior;
                direccion.Municipio = direccionDto.Municipio;
                direccion.idPerfilUsuario = direccionDto.IdPerfilUsuario;

                var result = _direccionServices.UpdateDireccion(id, direccion);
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
                var result = _direccionServices.DeleteDireccion(id);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return InternalServerError(ex);
            }
        }


     

    }
}


 
