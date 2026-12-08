using System;
using System.Collections.Generic;
using System.Text;

namespace EntityLayer.ProdAlquiler
{
    public class Propiedad
    {
        public int Id { get; set; }
        public string Direccion { get; set; }
        public string TipoPropiedad { get; set; }
        public int NumeroHabitaciones { get; set; }
        public decimal PrecioMensual { get; set; }
        public string Disponible { get; set; } // 'si' o 'no'
    }
}
