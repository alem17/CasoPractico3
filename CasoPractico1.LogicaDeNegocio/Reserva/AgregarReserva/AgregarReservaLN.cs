using CasoPractico1.Abstracciones.AccesoADatos.Habitaciones.AgregarHabitacion;
using CasoPractico1.Abstracciones.AccesoADatos.Reserva.AgregarReserva;
using CasoPractico1.Abstracciones.LogicaDeNegocios.General.GestionDeFechas;
using CasoPractico1.Abstracciones.LogicaDeNegocios.Reserva.AgregarReserva;
using CasoPractico1.Abstracciones.ModelosParaUI.Habitaciones;
using CasoPractico1.AccesoADatos.Habitaciones.AgregarHabitacion;
using CasoPractico1.AccesoADatos.Reserva.AgregarReserva;
using CasoPractico1.LogicaDeNegocio.General.GestionDeFechas;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CasoPractico1.LogicaDeNegocio.Reserva.AgregarReserva
{
    public class AgregarReservaLN : IAgregarReservaLN
    {
        private IAgregarReservaAD _agregarReservaAD;
        private IFecha _fecha;

        public AgregarReservaLN()
        {
            _agregarReservaAD = new AgregarReservaAD();
            _fecha = new Fecha();
        }

        public async Task<int> Agregar(ReservaAdministrativaDto laReservaParaGuardar ,int id_habitacion)
        {
            laReservaParaGuardar.FechaInicioReserva = _fecha.ObtenerFecha();
            laReservaParaGuardar.FechaDeRegistro = _fecha.ObtenerFecha();
            int cantidadDeFilasAfectas = await _agregarReservaAD.Agregar(laReservaParaGuardar , id_habitacion);
            return cantidadDeFilasAfectas;
        }
    }
}
