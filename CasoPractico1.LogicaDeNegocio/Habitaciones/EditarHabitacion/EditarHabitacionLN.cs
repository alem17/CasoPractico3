using CasoPractico1.Abstracciones.AccesoADatos.Habitaciones.EditarHabitacion;
using CasoPractico1.Abstracciones.LogicaDeNegocios.General.GestionDeFechas;
using CasoPractico1.Abstracciones.LogicaDeNegocios.Habitaciones.EditarHabitacion;
using CasoPractico1.Abstracciones.ModelosParaUI.Habitaciones;
using CasoPractico1.AccesoADatos.Habitaciones.EditarHabitacion;
using CasoPractico1.LogicaDeNegocio.General.GestionDeFechas;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CasoPractico1.LogicaDeNegocio.Habitaciones.EditarHabitacion
{
    public class EditarHabitacionLN : IEditarHabitacionLN
    {
        private IEditarHabitacionAD _editarHabitacionAD;
        private IFecha _fecha;

        public EditarHabitacionLN()
        {
            _editarHabitacionAD = new EditarHabitacionAD();
            _fecha = new Fecha();
        }

        public int Editar(HabitacionesDto laHabitacionParaGuardar)
        {
            laHabitacionParaGuardar.fechaDeModificacion = _fecha.ObtenerFecha();
            int cantidadDeFilasAfectadas = _editarHabitacionAD.Editar(laHabitacionParaGuardar);
            return cantidadDeFilasAfectadas;
        }
    }
}
