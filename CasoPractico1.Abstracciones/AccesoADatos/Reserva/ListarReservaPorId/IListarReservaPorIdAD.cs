using CasoPractico1.Abstracciones.ModelosParaUI.Habitaciones;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CasoPractico1.Abstracciones.AccesoADatos.Reserva.ListarReservaPorId
{
    public interface IListarReservaPorIdAD
    {
        ReservaDto Obtener(int idDeLaReservaABuscar);
    }
}
