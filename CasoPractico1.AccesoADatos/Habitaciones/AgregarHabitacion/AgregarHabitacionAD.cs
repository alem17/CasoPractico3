using CasoPractico1.Abstracciones.AccesoADatos.Habitaciones.AgregarHabitacion;
using CasoPractico1.Abstracciones.ModelosParaUI.Habitaciones;
using CasoPractico1.AccesoADatos.Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CasoPractico1.AccesoADatos.Habitaciones.AgregarHabitacion
{
    public class AgregarHabitacionAD : IAgregarHabitacionAD
    {
        private Contexto _elContexto;
        public AgregarHabitacionAD()
        {
            _elContexto = new Contexto();
        }
        public async Task<int> Agregar(HabitacionesDto laHabitacionParaGuardar)
        {
            int cantidadDeFilasAfectadas = 0;
            HabitacionesAD laHabitacionEnEntidad = ConvierteObjetoAEntidad(laHabitacionParaGuardar);
            _elContexto.Habitacione.Add(laHabitacionEnEntidad);
            cantidadDeFilasAfectadas = await _elContexto.SaveChangesAsync();
            return cantidadDeFilasAfectadas;
        }
        private HabitacionesAD ConvierteObjetoAEntidad(HabitacionesDto laHabitacionParaGuardar)
        {
            return new HabitacionesAD
            {
                codigo = laHabitacionParaGuardar.codigo,
                nombre = laHabitacionParaGuardar.nombre,
                cantHuespedes = laHabitacionParaGuardar.cantHuespedes,
                cantCamas = laHabitacionParaGuardar.cantBanos,
                cantBanos = laHabitacionParaGuardar.cantBanos,
                ubicacion = laHabitacionParaGuardar.ubicacion,
                responsableLimpieza = laHabitacionParaGuardar.responsableLimpieza,
                tipoHabitacion = laHabitacionParaGuardar.tipoHabitacion,
                costoLimpieza = laHabitacionParaGuardar.costoLimpieza,
                costoReserva = laHabitacionParaGuardar.costoReserva,
                fechaDeModificacion = laHabitacionParaGuardar.fechaDeModificacion,
                fechaDeRegistro = laHabitacionParaGuardar.fechaDeRegistro,
                estado = laHabitacionParaGuardar.estado
            };
        }
    }
}

