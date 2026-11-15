using ApiSistemaClinico.Data;
using ApiSistemaClinico.DTOs;
using ApiSistemaClinico.Interfaz;
using ApiSistemaClinico.Models;
using Microsoft.EntityFrameworkCore;

namespace ApiSistemaClinico.Servicios
{
    public class CitasServices : ICitas
    {
        private readonly ApplicationDbContext _context;
        public CitasServices(ApplicationDbContext context)
        {
            _context = context;
        }
        public async Task<List<CitasDTOs>> getCitas()
        {
            try
            {
                var citas = await _context.Citas
                    .Include(d => d.Doctores)
                    .Include(p => p.Pacientes)
                    .Select(s => new CitasDTOs
                    {
                        IdCita = s.IdCita,
                        Paciente = s.Pacientes.Nombre + " " + s.Pacientes.ApellidoPaterno + " " + s.Pacientes.ApellidoMaterno,
                        Medico = s.Doctores.Nombre + " " + s.Doctores.ApellidoPaterno + " " + s.Doctores.ApellidoMaterno,
                        FechaCita = s.FechaHoraCita.ToString("yyyy-MM-dd HH:mm"),
                        Estado = s.Estado,
                        MotivoConsulta = s.MotivoConsulta

                    }).ToListAsync();

                return citas;
            }catch(Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public async Task<List<CitasDTOs>> getCitasMedicas()
        {
            var citas = await _context.Citas
                 .Include(c => c.Doctores)
                 .Include(c => c.Pacientes)
                 .Where(c => c.Estado == "Pendiente")
                 .Select(c => new CitasDTOs
                 {
                     IdCita = c.IdCita,
                     IdPaciente = c.IdPaciente,
                     IdDoctor = c.IdDoctor,
                     FechaCita = c.FechaHoraCita.ToString("yyyy-MM-dd HH:mm"),
                     Estado = c.Estado,
                     MotivoConsulta = c.MotivoConsulta,
                     Medico = c.Doctores.Nombre + " " + c.Doctores.ApellidoPaterno + " " + c.Doctores.ApellidoMaterno,
                     Paciente = c.Pacientes.Nombre + " " + c.Pacientes.ApellidoPaterno + " " + c.Pacientes.ApellidoMaterno
                 }).ToListAsync();

            return citas;
        }

        public async Task<List<CitasPendientesDTOs>> getTotalCitas()
        {
            try
            {
                var resultado = await _context.Citas
                    .Where(c => c.FechaHoraCita != null)//filtro opcional para validar si hay datos nullos
                    .GroupBy(c => c.FechaHoraCita.Date) // Agrupamos ignorando la hora solo por la fecha (YYYY-MM-DD)
                    .Select(grupo => new CitasPendientesDTOs
                    {
                        FechaCita = grupo.Key, // la fecha del grupo
                        totalCita = grupo.Count() // El conteop total de registros en esa fecha
                    })
                    .OrderBy(x => x.FechaCita)
                    .ToListAsync();

                return resultado;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }

        }

        public async Task<int> insertarCitas(CitasRegistrarDTOs cita)
        {
            string formatoHora = cita.FechaHoraCita.ToString("HH:mm:ss");
            string[] Horacompleta = formatoHora.Split(':');
            int hora = Convert.ToInt32(Horacompleta[0]); //0019

            var citaexistente = _context.Citas
                .Where(c => c.IdDoctor == cita.IdDoctor &&
                 c.FechaHoraCita.Date == cita.FechaHoraCita.Date &&
                 c.FechaHoraCita.Hour == hora).FirstOrDefault();
            //c.FechaHoraCita.Hour   9   09


            if (citaexistente == null)
            {
                Citas citanew = new Citas();
                citanew.IdPaciente = cita.IdPaciente;
                citanew.IdDoctor = cita.IdDoctor;
                citanew.Estado = cita.Estado;
                citanew.MotivoConsulta = cita.MotivoConsulta;
                citanew.FechaHoraCita = cita.FechaHoraCita;

                _context.Citas.Add(citanew);

                await _context.SaveChangesAsync();

                return citanew.IdCita;

            }

            return 0;
        }
    }
}
