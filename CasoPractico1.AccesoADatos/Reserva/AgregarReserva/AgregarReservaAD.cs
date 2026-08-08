using CasoPractico1.Abstracciones.AccesoADatos.Reserva.AgregarReserva;
using CasoPractico1.Abstracciones.ModelosParaUI.Habitaciones;
using CasoPractico1.AccesoADatos.Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CasoPractico1.AccesoADatos.Reserva.AgregarReserva
{
    public class AgregarReservaAD : IAgregarReservaAD
    {
        private Contexto _elContexto;
        public AgregarReservaAD()
        {
            _elContexto = new Contexto();
        }
        public async Task<int> Agregar(ReservaAdministrativaDto laReservaParaGuardar , int id_habitacion)
        {
            ReservaAdministrativaAD laReservaEnEntidad = ConvierteObjetoAEntidad(laReservaParaGuardar , id_habitacion);
            _elContexto.Reservacione.Add(laReservaEnEntidad);
            await _elContexto.SaveChangesAsync();
            return laReservaEnEntidad.Id;
        }
        private ReservaAdministrativaAD ConvierteObjetoAEntidad(ReservaAdministrativaDto laReservaParaGuardar ,int id_habitacion)
        {
            return new ReservaAdministrativaAD
            {
                Id = laReservaParaGuardar.Id,
                NombreDeLaPersona = laReservaParaGuardar.NombreDeLaPersona,
                Identificacion = laReservaParaGuardar.Identificacion,
                Telefono = laReservaParaGuardar.Telefono,
                Correo = laReservaParaGuardar.Correo,
                FechaNacimiento = laReservaParaGuardar.FechaNacimiento,
                Direccion = laReservaParaGuardar.Direccion,
                MontoTotal = laReservaParaGuardar.MontoTotal,
                FechaInicioReserva = laReservaParaGuardar.FechaInicioReserva, 
                FechaFinReserva = laReservaParaGuardar.FechaFinReserva,
                FechaDeRegistro = laReservaParaGuardar.FechaDeRegistro,     
                IdHabitacion = id_habitacion
            };
        }
    }
}
