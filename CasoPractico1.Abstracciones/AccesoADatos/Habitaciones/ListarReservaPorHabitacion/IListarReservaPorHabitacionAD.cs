using CasoPractico1.Abstracciones.ModelosParaUI.Habitaciones;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CasoPractico1.Abstracciones.AccesoADatos.Habitaciones.ListarReservaPorHabitacion
{
    public interface IListarReservaPorHabitacionAD
    {
        List<ReservaAdministrativaDto> Obtener(int Id_Habitacion);
    }
}
