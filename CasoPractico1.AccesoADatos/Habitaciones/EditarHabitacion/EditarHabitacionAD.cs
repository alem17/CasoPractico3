using CasoPractico1.Abstracciones.AccesoADatos.Habitaciones.EditarHabitacion;
using CasoPractico1.Abstracciones.ModelosParaUI.Habitaciones;
using CasoPractico1.AccesoADatos.Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CasoPractico1.AccesoADatos.Habitaciones.EditarHabitacion
{
    public class EditarHabitacionAD : IEditarHabitacionAD
    {
        private Contexto _elContexto;
        public EditarHabitacionAD()
        {
            _elContexto = new Contexto();
        }

        public int Editar(HabitacionesDto laHabitacionParaGuardar)
        {
            int cantidadDeFilasAfectadas = 0;
            HabitacionesAD laHabitacionEnBaseDeDatos = _elContexto.Habitacione
                .Where(habitacionABuscar => habitacionABuscar.id == laHabitacionParaGuardar.id)
                .FirstOrDefault();
            if (laHabitacionEnBaseDeDatos != null)
            {
                laHabitacionEnBaseDeDatos.cantHuespedes = laHabitacionParaGuardar.cantHuespedes;
                laHabitacionEnBaseDeDatos.cantCamas = laHabitacionParaGuardar.cantCamas;
                laHabitacionEnBaseDeDatos.responsableLimpieza = laHabitacionParaGuardar.responsableLimpieza;
                laHabitacionEnBaseDeDatos.tipoHabitacion = laHabitacionParaGuardar.tipoHabitacion;
                laHabitacionEnBaseDeDatos.costoLimpieza = laHabitacionParaGuardar.costoLimpieza;
                laHabitacionEnBaseDeDatos.costoReserva = laHabitacionParaGuardar.costoReserva;
                laHabitacionEnBaseDeDatos.fechaDeModificacion = laHabitacionParaGuardar.fechaDeModificacion;
                laHabitacionEnBaseDeDatos.estado = laHabitacionParaGuardar.estado;
                cantidadDeFilasAfectadas = _elContexto.SaveChanges();
            }
            return cantidadDeFilasAfectadas;
        }
    }
}

