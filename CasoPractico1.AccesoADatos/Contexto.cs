using System.Data.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Remoting.Contexts;
using System.Text;
using System.Threading.Tasks;
using CasoPractico1.AccesoADatos.Entidades;

namespace CasoPractico1.AccesoADatos
{
    public class Contexto : DbContext
    {
        public Contexto()
        {
            Database.SetInitializer<Contexto>(null);
        }
        
        public DbSet<HabitacionesAD> Habitacione { get; set; }

        public DbSet<ReservaAdministrativaAD> Reservacione { get; set; }
    }
}
