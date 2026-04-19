using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data.Entity;
using Api_Services_Rest.Models.Dto;

namespace Api_Services_Rest.Services.Perfiles
{
    public class PerfilUsuarioServices
    {
        private Api_Services_rest.Dmain.Models.productosDBEntities dbEntities = null;

        public PerfilUsuarioServices()
        {
            dbEntities = new Api_Services_rest.Dmain.Models.productosDBEntities();
        }

        public List<Api_Services_rest.Dmain.Models.perfilUsuario> GetAllPerfilesUsuario()
        {
            try
            {
                return dbEntities.perfilUsuario.Include("direcciones").Include("telefonos").ToList();
            }
            catch (Exception ex)
            {
                return new List<Api_Services_rest.Dmain.Models.perfilUsuario>();
            }
        }

        public Api_Services_rest.Dmain.Models.perfilUsuario GetPerfilesUsuarioById(int id)
        {
            try
            {
                return dbEntities.perfilUsuario.Include("direcciones").Include("telefonos").FirstOrDefault(p => p.id == id);
            }
            catch (Exception ex)
            {
                return new Api_Services_rest.Dmain.Models.perfilUsuario();
            }
        }

        public int CreatePerfilUsuario(Api_Services_rest.Dmain.Models.perfilUsuario perfil, DireccionDto dirDto, TelefonosDto telDto)
        {
            var transaction = dbEntities.Database.BeginTransaction();
            try
            {
                dbEntities.perfilUsuario.Add(perfil);
                dbEntities.SaveChanges();
                int perfilId = perfil.id;

                if (dirDto != null && !string.IsNullOrEmpty(dirDto.Colonia))
                {
                    var direccion = new Api_Services_rest.Dmain.Models.direcciones();
                    direccion.calle = dirDto.Calle;
                    direccion.colonia = dirDto.Colonia;
                    direccion.NumInterior = dirDto.NumInterior;
                    direccion.NumExterior = dirDto.NumExterior;
                    direccion.Municipio = dirDto.Municipio;
                    direccion.idPerfilUsuario = perfilId;
                    dbEntities.direcciones.Add(direccion);
                    dbEntities.SaveChanges();
                }

                if (telDto != null && (!string.IsNullOrEmpty(telDto.Celular) || !string.IsNullOrEmpty(telDto.Casa)))
                {
                    var telefono = new Api_Services_rest.Dmain.Models.telefonos();
                    telefono.celular = telDto.Celular;
                    telefono.casa = telDto.Casa;
                    telefono.oficina = telDto.Oficina;
                    telefono.idPerfilUsuario = perfilId;
                    dbEntities.telefonos.Add(telefono);
                    dbEntities.SaveChanges();
                }

                transaction.Commit();
                return perfilId;
            }
            catch (Exception ex)
            {
                transaction.Rollback();
                throw ex;
            }
        }

        public bool UpdatePerfilUsuario(int id, Api_Services_rest.Dmain.Models.perfilUsuario perfil, DireccionDto dirDto, TelefonosDto telDto)
        {
            bool result = false;
            var transaction = dbEntities.Database.BeginTransaction();
            try
            {
                var existing = dbEntities.perfilUsuario.Find(id);
                if (existing == null)
                    return result;

                existing.nombre = perfil.nombre;
                existing.apellidoPaterno = perfil.apellidoPaterno;
                existing.apellidoMaterno = perfil.apellidoMaterno;
                existing.fechaNacimiento = perfil.fechaNacimiento;
                existing.rfc = perfil.rfc;
                existing.idUsuario = perfil.idUsuario;

                var existingDir = dbEntities.direcciones.FirstOrDefault(d => d.idPerfilUsuario == id);
                if (dirDto != null && !string.IsNullOrEmpty(dirDto.Colonia))
                {
                    if (existingDir != null)
                    {
                        existingDir.calle = dirDto.Calle;
                        existingDir.colonia = dirDto.Colonia;
                        existingDir.NumInterior = dirDto.NumInterior;
                        existingDir.NumExterior = dirDto.NumExterior;
                        existingDir.Municipio = dirDto.Municipio;
                    }
                    else
                    {
                        var nuevaDir = new Api_Services_rest.Dmain.Models.direcciones();
                        nuevaDir.calle = dirDto.Calle;
                        nuevaDir.colonia = dirDto.Colonia;
                        nuevaDir.NumInterior = dirDto.NumInterior;
                        nuevaDir.NumExterior = dirDto.NumExterior;
                        nuevaDir.Municipio = dirDto.Municipio;
                        nuevaDir.idPerfilUsuario = id;
                        dbEntities.direcciones.Add(nuevaDir);
                    }
                }
                else if (existingDir != null)
                {
                    dbEntities.direcciones.Remove(existingDir);
                }

                var existingTel = dbEntities.telefonos.FirstOrDefault(t => t.idPerfilUsuario == id);
                if (telDto != null && (!string.IsNullOrEmpty(telDto.Celular) || !string.IsNullOrEmpty(telDto.Casa)))
                {
                    if (existingTel != null)
                    {
                        existingTel.celular = telDto.Celular;
                        existingTel.casa = telDto.Casa;
                        existingTel.oficina = telDto.Oficina;
                    }
                    else
                    {
                        var nuevoTel = new Api_Services_rest.Dmain.Models.telefonos();
                        nuevoTel.celular = telDto.Celular;
                        nuevoTel.casa = telDto.Casa;
                        nuevoTel.oficina = telDto.Oficina;
                        nuevoTel.idPerfilUsuario = id;
                        dbEntities.telefonos.Add(nuevoTel);
                    }
                }
                else if (existingTel != null)
                {
                    dbEntities.telefonos.Remove(existingTel);
                }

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

        public bool DeletePerfilUsuario(int id)
        {
            bool result = false;
            var transaction = dbEntities.Database.BeginTransaction();
            try
            {
                var perfil = dbEntities.perfilUsuario
                    .Include("direcciones")
                    .Include("telefonos")
                    .FirstOrDefault(p => p.id == id);

                if (perfil == null)
                    return result;

                if (perfil.direcciones != null && perfil.direcciones.Any())
                {
                    dbEntities.direcciones.RemoveRange(perfil.direcciones);
                }

                if (perfil.telefonos != null && perfil.telefonos.Any())
                {
                    dbEntities.telefonos.RemoveRange(perfil.telefonos);
                }

                dbEntities.perfilUsuario.Remove(perfil);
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