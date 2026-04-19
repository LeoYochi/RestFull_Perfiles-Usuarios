using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data.Entity;

namespace Api_Services_Rest.Services.Telefono
{
    public class TelefonoServices
    {
        private Api_Services_rest.Dmain.Models.productosDBEntities dbEntities = null;

        public TelefonoServices()
        {
            dbEntities = new Api_Services_rest.Dmain.Models.productosDBEntities();
        }

        public Api_Services_rest.Dmain.Models.telefonos GetTelefonoById(int id)
        {
            try
            {
                return dbEntities.telefonos.FirstOrDefault(p => p.id == id);
            }
            catch (Exception ex)
            {
                return new Api_Services_rest.Dmain.Models.telefonos();
            }
        }

        public Api_Services_rest.Dmain.Models.telefonos GetTelefonoByNumber(string number)
        {
            try
            {
                return dbEntities.telefonos.FirstOrDefault(p => p.celular.Equals(number));
            }
            catch (Exception ex)
            {
                return new Api_Services_rest.Dmain.Models.telefonos();
            }
        }

        public Api_Services_rest.Dmain.Models.telefonos GetTelefonoByUserId(int idUsuarioPerfil)
        {
            try
            {
                return dbEntities.telefonos.Include("perfilUsuario").FirstOrDefault(p => p.idPerfilUsuario == idUsuarioPerfil);
            }
            catch (Exception ex)
            {
                return new Api_Services_rest.Dmain.Models.telefonos();
            }
        }

        public List<Api_Services_rest.Dmain.Models.telefonos> GetAllTelefonos()
        {
            try
            {
                return dbEntities.telefonos.Include("perfilUsuario").ToList();
            }
            catch (Exception ex)
            {
                return new List<Api_Services_rest.Dmain.Models.telefonos>();
            }
        }

        public bool CreateTelefono(Api_Services_rest.Dmain.Models.telefonos telefono)
        {
            bool result = false;
            var transaction = dbEntities.Database.BeginTransaction();
            try
            {
                dbEntities.telefonos.Add(telefono);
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

        public bool UpdateTelefono(int id, Api_Services_rest.Dmain.Models.telefonos telefono)
        {
            bool result = false;
            var transaction = dbEntities.Database.BeginTransaction();
            try
            {
                var existing = dbEntities.telefonos.Find(id);
                if (existing == null)
                    return result;

                existing.celular = telefono.celular;
                existing.casa = telefono.casa;
                existing.oficina = telefono.oficina;
                existing.idPerfilUsuario = telefono.idPerfilUsuario;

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

        public bool DeleteTelefono(int id)
        {
            bool result = false;
            var transaction = dbEntities.Database.BeginTransaction();
            try
            {
                var telefono = dbEntities.telefonos.Find(id);
                if (telefono == null)
                    return result;

                dbEntities.telefonos.Remove(telefono);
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