using Api_Services_Rest.Mapper;
using Api_Services_Rest.Models.Dto;
using Api_Services_Rest.Services.Telefono;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using System.Web.Http.Cors;

namespace Api_Services_Rest.Controllers.V1
{
    [RoutePrefix("api/v1/Telefonos")]
    [EnableCors(origins: "*", headers: "*", methods: "*")]
    public class TelefonosController : ApiController
    {
        private TelefonoServices _telefonoServices;

        public TelefonosController()
        {
            _telefonoServices = new TelefonoServices();
        }

        [HttpGet]
        [Route("{id:int}")]
        public IHttpActionResult GettelefonoById(int id)
        {
            var telefonoDto = AutoMapperConfig.Mapper.Map<Api_Services_Rest.Models.Dto.TelefonosDto>(_telefonoServices.GetTelefonoById(id));
            return Json(telefonoDto);
        }

        [HttpGet]
        [Route("numero/{celular}")]
        public IHttpActionResult GetTelefonoByNumber(string celular)
        {
           var telefonoDto = AutoMapperConfig.Mapper.Map<Api_Services_Rest.Models.Dto.TelefonosDto>(_telefonoServices.GetTelefonoByNumber(celular));
            return Json(telefonoDto);
        }

        [HttpGet]
        [Route("")]
        public IHttpActionResult GetAll()
        {
            var telefonos = _telefonoServices.GetAllTelefonos();
            var telefonosDto = AutoMapperConfig.Mapper.Map<List<Api_Services_Rest.Models.Dto.TelefonosDto>>(telefonos);
            return Json(telefonosDto);
        }

        [HttpPost]
        [Route("")]
        public IHttpActionResult Create([FromBody] Api_Services_Rest.Models.Dto.TelefonosDto telefonoDto)
        {
            try
            {
                var telefono = new Api_Services_rest.Dmain.Models.telefonos();
                telefono.celular = telefonoDto.Celular;
                telefono.casa = telefonoDto.Casa;
                telefono.oficina = telefonoDto.Oficina;
                telefono.idPerfilUsuario = telefonoDto.IdPerfilUsuario;

                var result = _telefonoServices.CreateTelefono(telefono);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return InternalServerError(ex);
            }
        }

        [HttpPut]
        [Route("{id:int}")]
        public IHttpActionResult Update(int id, [FromBody] Api_Services_Rest.Models.Dto.TelefonosDto telefonoDto)
        {
            try
            {
                var telefono = new Api_Services_rest.Dmain.Models.telefonos();
                telefono.celular = telefonoDto.Celular;
                telefono.casa = telefonoDto.Casa;
                telefono.oficina = telefonoDto.Oficina;
                telefono.idPerfilUsuario = telefonoDto.IdPerfilUsuario;

                var result = _telefonoServices.UpdateTelefono(id, telefono);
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
                var result = _telefonoServices.DeleteTelefono(id);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return InternalServerError(ex);
            }
        }

    }
}
