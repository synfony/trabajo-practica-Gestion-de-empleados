public class Empleado
{
    public Guid Id  { get; set; }
    public string Nombre  { get; set; }
    public byte Edad  { get; set; }
    public string NumeroDeIdentificacion  { get; set; }
    public string Posicion  { get; set; }
    public double Salario  { get; set; }

    public Empleado(string nombre, byte edad, string numeroIdentificacion, string posicion, double salario)
    {
        Id = Guid.NewGuid();
        Nombre = nombre;
        Edad = edad;
        NumeroDeIdentificacion = numeroIdentificacion;
        Posicion = posicion;
        Salario = salario;
    }
    public double CalculoBonificacion()
    {
        double porcentaje = Salario * 0.10;
        double bonificacion = Salario + porcentaje;
        return bonificacion;
    }

    public void Informacion () {
        Console.WriteLine("----- Información del Empleado -----");
        Console.WriteLine($"ID: {Id}");
        Console.WriteLine($"Nombre: {Nombre}");
        Console.WriteLine($"Edad: {Edad}");
        Console.WriteLine($"Identificación: {NumeroDeIdentificacion}");
        Console.WriteLine($"Posición: {Posicion}");
        Console.WriteLine($"Salario: {Salario:C}");
    }
}

