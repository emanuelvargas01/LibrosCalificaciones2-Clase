using System;
using System.Collections.Generic;
using System.Diagnostics.Contracts;
using System.Text;

namespace LibrosCalificaciones2
{
    public class MiLibroCalificaciones
    {
        public bool ValidarNombreC(string nombreC)
        {
            if (string.IsNullOrWhiteSpace(nombreC)) {
                return false;
            }
            foreach (char c in nombreC)
            {
                if (!char.IsLetter(c) && !char.IsWhiteSpace(c))
                {
                    return false;
                }
            }
            
            return true;
        }
        public void MostrarMensaje(string nombreCurso)
        {
            Console.WriteLine("Bienvendio al libro de calificaciones para: \n{0}", nombreCurso);
        }
    }
}
