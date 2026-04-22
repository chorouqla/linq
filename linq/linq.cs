
using Microsoft.VisualBasic;

List<Empleado> empleados = new List<Empleado>
{
new Empleado ("Laura", 28, "Marketing"),
new Empleado ("Carlos", 35, "Ventas"),
new Empleado ("Sofía", 23, "Marketing"),
new Empleado ("Javier", 42, "Finanzas"),
new Empleado ("Marta", 31, "Ventas")
};

//Obtener empleados menores de 20 años

public class Empleado
{
    public string Nombre { get; set; }
    public int Edad { get; set; }
    public string Departamento { get; set; }
    public Empleado(string nombre, int edad, string
    departamento)
    {
        Nombre = nombre;
        Edad = edad;
        Departamento = departamento;
    }

    // ● Obtener empleados menores de 20 años
 var menores20 = from e in empleados where e.Edad < 20 select e;
    // ● Haz una media de edad de todos los empleados
 double media = (from e in empleados select e.Edad).Average();
    // ● Ordena la lista de empleados por departamento en orden ascendente
 var ordenados = from e in empleados orderby e.Departamento ascending select e;
    // ● Selecciona el empleado de mayor edad
 var mayor = (from e in empleados orderby e.Edad descending select e).First();
    // ● Selecciona el primer empleado que tenga más de 30 años
    var mayorde30 = (from e in empleados where e.Edad >30 select e).FirstOrDefault();
//     First() → si no encuentra nada, lanza una excepción ❌
// FirstOrDefault() → si no encuentra nada, devuelve null ✅ (más seguro)

    // ● Selecciona los 2 primeros empleados
 var primeros = (from e in empleados select e).Take(2);
}

