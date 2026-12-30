// =================== Crear Alumnos con Listas =========================
using System.Runtime.InteropServices;

var alumno1 = new Alumno("Eduardo", 21101, new List<int> { 8, 9, 7 });
var alumno2 = new Alumno("Aldo", 21102, new List<int> { 10, 9, 9 });
var alumno3 = new Alumno("Josué", 21103, new List<int> { 6, 5, 7 });


// =================== Igualdad en Clases =============================
var claseA = new AlumnoClase { Nombre = "Edgar", NumeroControl = 21104, Calificaciones = new List<int> { 9, 8, 7 } };
var claseB = new AlumnoClase { Nombre = "Edgar", NumeroControl = 21104, Calificaciones = new List<int> { 9, 8, 7 } };
Console.WriteLine($"Clases con los mismos datos: {claseA == claseB}");      // False

//===================== Igualdad en records: los records comparan por valor y comparten la MISMA lista
var listaCompartida = new List<int> { 10, 9, 8 };
var alumno4 = new Alumno("Edgar", 21104, listaCompartida);
var alumno5 = new Alumno("Edgar", 21104, listaCompartida);
Console.WriteLine($"Records con lista COMPARTIDA: {alumno4 == alumno5}");   // True

// ¡Trampa! Mismos números, lista NUEVA
var alumno6 = new Alumno("Edgar", 21104, new List<int> { 10, 9, 8 });
Console.WriteLine($"Records con listas DISTINTAS: {alumno4 == alumno6}");   // False

// =================== Copia con 'with' ==============================
var alumno7 = alumno1 with { Nombre = "Eduardo Juárez" };
Console.WriteLine($"Original: {alumno1.Nombre} | Copia: {alumno7.Nombre}"); // Original: Eduardo | Copia: Eduardo Juárez

// =================== Alumno Reprobado ==============================
var alumnoReprobado = new Alumno("Karla", 21105, new List<int> { 5, 5, 5 });



//=================== Listas y Promedio  =============================

var alumnos = new List<Alumno> { alumno1, alumno2, alumno3, alumnoReprobado };

foreach (var alumno in alumnos)
{
    //int suma = 0;
    // foreach (var calificacion in alumno.Calificaciones)
    //{
    //     suma += calificacion;
    //}
    //double promedio = (double)suma / alumno.Calificaciones.Count;




    double promedio = alumno.Calificaciones.Average();

    Console.WriteLine($"Alumno: {alumno.Nombre} ({alumno.Matricula})  Promedio: {promedio:F2} calificacion maxima: {alumno.Calificaciones.Max()} y mínima: {alumno.Calificaciones.Min()}");
}
//==================== Reprobados ==========================

var reprobados = alumnos.Where(a => a.Calificaciones.Average() < 6).ToList();

foreach (var reprobado in reprobados)
{
    Console.WriteLine($"Alumno reprobado: {reprobado.Nombre} ({reprobado.Matricula}) Promedio: {reprobado.Calificaciones.Average():F2} calificacion maxima: {reprobado.Calificaciones.Max()} y mínima: {reprobado.Calificaciones.Min()}");
}
Console.WriteLine($"Total de reprobados: {reprobados.Count}");



//=================== Modificar Listas  =============================
alumno1.Calificaciones.Add(10);   // se agrega al ORIGINAL
Console.WriteLine($"{alumno1.Nombre}: {string.Join(", ", alumno1.Calificaciones)}");

alumno1.Calificaciones.Remove(7); // se elimina del ORIGINAL
Console.WriteLine($"{alumno1.Nombre}: {string.Join(", ", alumno1.Calificaciones)}");
Console.WriteLine($"{alumno7.Nombre}: {string.Join(", ", alumno7.Calificaciones)}"); // Alumno 7 comparte la lista con alumno1, así que también se ve afectado por los cambios en la lista de calificaciones de alumno1


//================== Ranking de Alumnos =========================
// Predicción: Aldo, Eduardo, Josué, Karla
// (Eduardo sale con 9.00 porque arriba le agregamos un 10 y le quitamos el 7)
int posicion = 1;
foreach (var alumno in alumnos.OrderByDescending(a => a.Calificaciones.Average()))
{
    Console.WriteLine($"Tu posición {posicion}. Alumno: {alumno.Nombre} ({alumno.Matricula}) Promedio: {alumno.Calificaciones.Average():F2}");
    posicion++;
}


//================== Mejor del grupo =========================
var mejorAlumno = alumnos.OrderByDescending(a => a.Calificaciones.Average()).First();
Console.WriteLine($"Mejor Alumno: {mejorAlumno.Nombre} ({mejorAlumno.Matricula}) Promedio: {mejorAlumno.Calificaciones.Average():F2}");


//================== Preguntas con Any ============================

bool hayReprobados = alumnos.Any(a => a.Calificaciones.Average() < 6);
Console.WriteLine($"¿Hay reprobados? {hayReprobados}");     // Sí hay reprobados Karla, así que es true

bool algunAlumnoSaco10 = alumnos.Any(a => a.Calificaciones.Any(c => c == 10));
Console.WriteLine($"¿Algún alumno sacó 10? {algunAlumnoSaco10}");       // Sí Aldo, así que la es true

bool algunAlumnoSaco0 = alumnos.Any(a => a.Calificaciones.Any(c => c == 0));
Console.WriteLine($"¿Algún alumno sacó 0? {algunAlumnoSaco0}");     // No hay alumnos con 0, así que es false


//====================== Ejecución diferida =========================================

var consultaReprobados = alumnos.Where(a => a.Calificaciones.Average() < 6);
var fotoReprobados = alumnos.Where(a => a.Calificaciones.Average() < 6).ToList();
var alumno8 = new Alumno("Victor", 21108, new List<int> { 4, 5, 3 });
alumnos.Add(alumno8);

Console.WriteLine($"Total de reprobados (ejecución diferida): {consultaReprobados.Count()}");  // 2
Console.WriteLine($"Total de reprobados (foto): {fotoReprobados.Count}");  // 1


//=================== Declaraciones de tipos: SIEMPRE al final ======================
public record Alumno(string Nombre, int Matricula, List<int> Calificaciones);

public class AlumnoClase
{
    public string Nombre { get; set; } = "";
    public int NumeroControl { get; set; }
    public List<int> Calificaciones { get; set; } = new();
}


