using Api_Services_Rest.Mapper;
using Api_Services_Rest.Models.Dto;
using Api_Services_Rest.Services.Roles;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using System.Web.Http.Cors;

namespace Api_Services_Rest.Controllers.V1
{
    [RoutePrefix("api/roles")]
    [EnableCors(origins: "*", headers: "*", methods: "*")]
    public class RolesController : ApiController
    {
        private RolesServices rolesServices = null;

        // O references
        public RolesController()
        {
            rolesServices = new RolesServices();
        }

        [HttpPost]
        [Route("")]
        // O references
        public IHttpActionResult Create([FromBody]RolesDto rolesDto)
        {
            try
            {
                Api_Services_rest.Dmain.Models.roles role = new Api_Services_rest.Dmain.Models.roles();
                AutoMapperConfig.Mapper.Map(rolesDto, role);
                var result = rolesServices.CreateRole(role);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return InternalServerError(ex);
            }
        }



        [HttpPut]
        [Route("{id:int}")]
        // 0 referencias
        public IHttpActionResult Update([FromUri] int id, [FromBody] RolesDto rolesDto)
        {
            try
            {
                Api_Services_rest.Dmain.Models.roles rol = new Api_Services_rest.Dmain.Models.roles();
                AutoMapperConfig.Mapper.Map(rolesDto, rol);
                var result = rolesServices.UpdateRole(id, rol);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return InternalServerError(ex);
            }
        }


        [HttpDelete]
        [Route("{id:int}")]
        // O referencias
        public IHttpActionResult Delete([FromUri] int id)
        {
            try
            {
                var result = rolesServices.DeleteRole(id);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return InternalServerError(ex);
            }
        }



        [HttpGet]
        [Route("")]
        // O referencia
        public IHttpActionResult GetAll()
        {
            try
            {
                var roles = rolesServices.GetRoles();
                var rolesDto = AutoMapperConfig.Mapper.Map<List<RolesDto>>(roles);
                return Json(rolesDto);
            }
            catch (Exception ex)
            {
                return InternalServerError(ex);
            }
        }


        [HttpGet]
        [Route("nombre/{valor}")]
        // O referencias
        public IHttpActionResult GetByName(string valor)
        {
            try
            {
                var rol = rolesServices.GetRoleByValor(valor);
                var rolDto = AutoMapperConfig.Mapper.Map<RolesDto>(rol);
                return Ok(rolDto);
            }
            catch (Exception ex)
            {
                return BadRequest("Ocurrio un Error en el Servidor");
            }
        }



    }
}