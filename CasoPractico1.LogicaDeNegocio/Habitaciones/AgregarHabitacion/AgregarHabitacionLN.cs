using CasoPractico1.Abstracciones.AccesoADatos.Habitaciones.AgregarHabitacion;
using CasoPractico1.Abstracciones.LogicaDeNegocios.General.GestionDeFechas;
using CasoPractico1.Abstracciones.LogicaDeNegocios.Habitaciones.AgregarHabitacon;
using CasoPractico1.Abstracciones.ModelosParaUI.Habitaciones;
using CasoPractico1.AccesoADatos.Habitaciones.AgregarHabitacion;
using CasoPractico1.LogicaDeNegocio.General.GestionDeFechas;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CasoPractico1.LogicaDeNegocio.Habitaciones.AgregarHabitacion
{
    public class AgregarHabitacionLN : IAgregarHabitacionLN
    {
        private IAgregarHabitacionAD _agregarHabitacionAD;
        private IFecha _fecha;

        public AgregarHabitacionLN()
        {
            _agregarHabitacionAD = new AgregarHabitacionAD();
            _fecha = new Fecha();
        }

        public async Task<int> Agregar(HabitacionesDto laHabitacionParaGuardar)
        {
            laHabitacionParaGuardar.fechaDeRegistro = _fecha.ObtenerFecha();
            laHabitacionParaGuardar.fechaDeModificacion = null;
            laHabitacionParaGuardar.estado = true;
            int cantidadDeFilasAfectas = await _agregarHabitacionAD.Agregar(laHabitacionParaGuardar);
            return cantidadDeFilasAfectas;
        }
    }
}
