using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data.Entity;
using Api_Services_Rest.Models;
using System.Linq.Expressions;


namespace Api_Services_Rest.Services.Direccion
{
    public class DireccionServices
    {
        private Api_Services_rest.Dmain.Models.productosDBEntities dbEntities = null;

        public DireccionServices()
        {
            dbEntities = new Api_Services_rest.Dmain.Models.productosDBEntities();
        }

        public List<Api_Services_rest.Dmain.Models.direcciones> GetDirecciones()
        {
            try
            {
                return dbEntities.direcciones.Include("perfilUsuario").ToList();
            }
            catch (Exception ex)
            {
                return new List<Api_Services_rest.Dmain.Models.direcciones>();
            }
        }

        public Api_Services_rest.Dmain.Models.direcciones GetDireccionById(int id)
        {
            try
            {
                return dbEntities.direcciones
                    .Include("perfilUsuario")
                    .Where(p => p.id == id)
                    .FirstOrDefault();
            }
            catch (Exception ex)
            {
                return new Api_Services_rest.Dmain.Models.direcciones();
            }
        }

        public bool CreateDireccion(Api_Services_rest.Dmain.Models.direcciones direccion)
        {
            bool result = false;
            var transaction = dbEntities.Database.BeginTransaction();
            try
            {
                dbEntities.direcciones.Add(direccion);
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

        public bool UpdateDireccion(int id, Api_Services_rest.Dmain.Models.direcciones direccion)
        {
            bool result = false;
            var transaction = dbEntities.Database.BeginTransaction();
            try
            {
                var existing = dbEntities.direcciones.Find(id);
                if (existing == null)
                    return result;

                existing.calle = direccion.calle;
                existing.colonia = direccion.colonia;
                existing.NumInterior = direccion.NumInterior;
                existing.NumExterior = direccion.NumExterior;
                existing.Municipio = direccion.Municipio;
                existing.idPerfilUsuario = direccion.idPerfilUsuario;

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

        public bool DeleteDireccion(int id)
        {
            bool result = false;
            var transaction = dbEntities.Database.BeginTransaction();
            try
            {
                var direccion = dbEntities.direcciones.Find(id);
                if (direccion == null)
                    return result;

                dbEntities.direcciones.Remove(direccion);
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

    }
}