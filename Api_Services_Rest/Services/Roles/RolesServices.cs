using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Api_Services_Rest.Services.Roles
{
    public class RolesServices
    {
        private Api_Services_rest.Dmain.Models.productosDBEntities dbEntities = null;

        // O references
        public RolesServices()
        {
            dbEntities = new Api_Services_rest.Dmain.Models.productosDBEntities();
        }

        // O references
        public bool CreateRole(Api_Services_rest.Dmain.Models.roles roles)
        {
            bool result = false;
            var transaction = dbEntities.Database.BeginTransaction();
            try
            {
                dbEntities.roles.Add(roles); // aqui agreggo de forma virtual el rol a la base de datos
                dbEntities.SaveChanges(); // aqui se hace el commit a la base de datos
                transaction.Commit();
                result = true;
                return result;
            }
            catch (Exception ex)
            {
                transaction.Rollback();
                return result;
            }
        }


        public bool UpdateRole(int id, Api_Services_rest.Dmain.Models.roles roles)
        {
            bool result = false;
            var transaction = dbEntities.Database.BeginTransaction();
            try
            {
                // voy a la base de datos a buscar la entidad rol para saber si existe, si no existe retorno false,
                // y luego hago el commit a la base de datos
                var rol = dbEntities.roles.Find(id);
                if (rol == null)
                    return result;

                if (rol.id != id)
                {
                    return result;
                }
                rol.strValor = roles.strValor;
                rol.strDescripcion = roles.strDescripcion;
                dbEntities.SaveChanges();
                transaction.Commit();
                result = true;
                return result;
            }
            catch (Exception ex)
            {
                transaction.Rollback();
                return result;
            }
        }

        public bool DeleteRole(int id)
        {
            bool result = false;
            var transaction = dbEntities.Database.BeginTransaction();
            try
            {
                var rol = dbEntities.roles.Include("UsuarioRoles").FirstOrDefault(r => r.id == id);

                if (rol == null)
                    return result;

                var usuarioRoles = rol.UsuarioRoles.ToList();

                if (usuarioRoles.Count > 0)
                {
                    foreach (var item in usuarioRoles)
                    {
                        dbEntities.UsuarioRoles.Remove(item);
                    }
                }

                dbEntities.roles.Remove(rol);
                dbEntities.SaveChanges();
                transaction.Commit();
                result = true;
                return result;
            }
            catch (Exception ex)
            {
                transaction.Rollback();
                return result;
            }
        }


        public List<Api_Services_rest.Dmain.Models.roles> GetRoles()
        {
            return dbEntities.roles.ToList();
        }


        // 0 references
        public Api_Services_rest.Dmain.Models.roles GetRoleById(int id)
        {
            return dbEntities.roles.Find(id);
        }

        // 0 references
        public Api_Services_rest.Dmain.Models.roles GetRoleByValor(string valor)
        {
            return dbEntities.roles.FirstOrDefault(r => r.strValor == valor);
        }


    }
}