using ApiSistemaClinico.Data;
using ApiSistemaClinico.DTOs;
using ApiSistemaClinico.Interfaz;
using ApiSistemaClinico.Models;

namespace ApiSistemaClinico.Servicios
{
    public class ConsultaServices : IConsulta
    {
        private readonly ApplicationDbContext _contex;

        public ConsultaServices(ApplicationDbContext contex)
        {
            _contex = contex;
        }
        public async Task<int> insertConsultas(ConsultaDTOs consulta)
        {
            try
            {
                HistorialClinico historialnew = new HistorialClinico();

                historialnew.IdCita = consulta.IdCita;
                historialnew.FechaConsulta = DateTime.Now;
                historialnew.MotivoConsulta = consulta.MotivoConsulta;
                historialnew.Sintomas = consulta.Sintomas;
                historialnew.Diagnostico = consulta.Diagnostico;
                historialnew.Observaciones = consulta.Observaciones;

                _contex.HistorialClinico.Add(historialnew);

                await _contex.SaveChangesAsync();

                if (historialnew.IdHistorialClinico <= 0)
                    throw new Exception("No se registro el historial clinico");

                Recetas recetanew = new Recetas();

                recetanew.IdHistorialClinico = historialnew.IdHistorialClinico;
                recetanew.FechaEmision = DateTime.Now;
                recetanew.InstruccionesGenerales = consulta.InstruccionesGenerales;
                _contex.Recetas.Add(recetanew);
                await _contex.SaveChangesAsync();


                if (recetanew.IdReceta <= 0)
                    throw new Exception("No se registro la Receta Medica");

                if (consulta.Detalles.Count > 0)
                {
                    foreach (DetalleRecetaDTOs detalle in consulta.Detalles)
                    {
                        DetalleRecetas detalleRecetaNew = new DetalleRecetas();

                        detalleRecetaNew.IdReceta = recetanew.IdReceta;
                        detalleRecetaNew.NombreMedicamento = detalle.NombreMedicamento;
                        detalleRecetaNew.Dosis = detalle.Dosis;
                        detalleRecetaNew.Frecuencia = detalle.Frecuencia;
                        detalleRecetaNew.IndicacionesEspeciales = detalle.IndicacionesEspeciales;

                        _contex.DetalleRecetas.Add(detalleRecetaNew);
                        await _contex.SaveChangesAsync();
                    }
                }


                return historialnew.IdHistorialClinico;
            }catch(Exception ex)
            {
                throw new Exception(ex.Message);
            }


        }
    }
}
