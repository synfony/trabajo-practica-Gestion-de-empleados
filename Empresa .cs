public class Empresa
{
    public Guid Id { get; set; }
    public string Nombre { get; set; }
    public string Direccion { get; set; }
    public List<Empleado> ListaEmpleados { get; set; }

    public Empresa(string nombre, string direccion)
    {
        Id = Guid.NewGuid();
        Nombre = nombre;
        Direccion = direccion;
        ListaEmpleados = new List<Empleado>();

    }

    public void AgregarEmpleado()
    {

        Console.WriteLine("Formulario para agregar empleado");
        Console.Write("Nombre Completo: ");
        string nombre = Console.ReadLine();

        Console.Write("Numero de identificacion: ");
        string numeroIdentificacion = Console.ReadLine();

        Console.Write("Posición: ");
        string posicion = Console.ReadLine();

        Console.Write("Edad: ");
        byte edad = byte.Parse(Console.ReadLine());

        Console.Write("Salario: ");
        double salario = double.Parse(Console.ReadLine());

        Empleado nuevoEmpleado = new Empleado(nombre, edad, numeroIdentificacion, posicion, salario);
        ListaEmpleados.Add(nuevoEmpleado);
    }

    public void BorrarEmpleado()
    {
        Console.WriteLine("Formulario para borrar empleado:");
        Console.Write("Nombre Completo Del Empleado: ");
        string nombre = Console.ReadLine();

        if (ListaEmpleados.Count == 0)
        {
            Console.WriteLine("No hay empleados registrados.");
            return;
        }

        foreach (var empleado in ListaEmpleados)
        {
            if (empleado.Nombre == nombre)
            {
                ListaEmpleados.Remove(empleado);
            }
        }
    }

    public void MostrarEmpleados()
    {
        Console.WriteLine("Lista de Empleados");

        if (ListaEmpleados.Count == 0)
        {
            Console.WriteLine("No hay empleados registrados.");
            return;
        }

        foreach (var empleado in ListaEmpleados)
        {
            empleado.Informacion();
            Console.WriteLine("");
        }
    }

    public void ActualizarUsuario()
    {
        Console.WriteLine("Formulario para Actualizar empleado:");
        Console.Write("Identificacion del empleado: ");
        string numeroregistrado = Console.ReadLine();

        if (ListaEmpleados.Count == 0)
        {
            Console.WriteLine("No hay empleados registrados.");
            return;
        }

        foreach (var empleado in ListaEmpleados)
        {
            if (empleado.NumeroDeIdentificacion == numeroregistrado)
            {
                Console.WriteLine("Formulario para actualizar empleado");

                Console.Write("Nombre Completo: ");
                empleado.Nombre = Console.ReadLine();

                Console.Write("Numero de identificacion: ");
                empleado.NumeroDeIdentificacion = Console.ReadLine();

                Console.Write("Posición: ");
                empleado.Posicion = Console.ReadLine();

                Console.Write("Edad: ");
                empleado.Edad = byte.Parse(Console.ReadLine());

                Console.Write("Salario: ");
                empleado.Salario = double.Parse(Console.ReadLine());

                Console.WriteLine("Empleado actualizado correctamente");
            }
        }
    }

    public void BuscarEmpleado()
    {
        Console.WriteLine("Formulario para Actualizar empleado:");
        Console.Write("Identificacion del empleado: ");
        string numeroregistrado = Console.ReadLine();


        foreach (var empleado in ListaEmpleados)
        {
            empleado.Informacion();
        }
    }

    public void MostrarEmpleadosPorCargo()
    {
        Console.WriteLine("Formulario para Actualizar empleado:");
        Console.Write("Identificacion del empleado: ");
        string posicionregistrada = Console.ReadLine();

        if (ListaEmpleados.Count == 0)
        {
            Console.WriteLine("No hay empleados registrados.");
            return;
        }

        foreach (var empleado in ListaEmpleados)
        {
            if (empleado.Posicion == posicionregistrada);
        }
    }
}