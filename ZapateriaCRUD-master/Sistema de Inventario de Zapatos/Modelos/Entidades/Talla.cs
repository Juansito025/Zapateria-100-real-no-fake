using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Modelos.Entidades
{
    public class Talla
    {
        private int idTalla;
        private int idzapato;
        private string tallazapato;
        private int cantidad;

        public int IdTalla { get => idTalla; set => idTalla = value; }
        public int Idzapato { get => idzapato; set => idzapato = value; }
        public string Tallazapato { get => tallazapato; set => tallazapato = value; }
        public int Cantidad { get => cantidad; set => cantidad = value; }
    }
}
