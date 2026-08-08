using CasoPractico1.Abstracciones.ModelosParaUI.Habitaciones;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CasoPractico1.Abstracciones.LogicaDeNegocios.Reserva.ListarReserva
{
    public interface IListarReservaLN
    {
        List<HabitacionesDto> Obtener();
    }
}
