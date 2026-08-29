namespace LibrosCalificaciones2
{
    public class LibroCalificaciones2
    {
        static void Main(string[] args)
        {
            MiLibroCalificaciones MyLibro = new MiLibroCalificaciones();

            string nombreDelCurso;
            while (true) {
                Console.WriteLine("Por favor ingrese el nombre del curso: ");
                nombreDelCurso = Console.ReadLine();
                if (MyLibro.ValidarNombreC(nombreDelCurso)) {
                    break;
                }
                Console.WriteLine("El nombre del curso no es valido");
            }
            MyLibro.MostrarMensaje(nombreDelCurso);
        }
    }
}
