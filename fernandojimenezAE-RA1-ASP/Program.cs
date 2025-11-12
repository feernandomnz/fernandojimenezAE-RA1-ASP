using System;
using System.Collections.Generic;

// Ejercicio 1: Contenido
abstract class Contenido
{
    // Encapsulación: atributos privados con propiedades públicas
    private string titulo;
    private double duracion;

    public string Titulo { get { return titulo; } }
    public double Duracion { get { return duracion; } }

    // Constructor
    public Contenido(string titulo, double duracion)
    {
        this.titulo = titulo;
        this.duracion = duracion >= 1 ? duracion : 1;
    }

    // Abstracción: métodos que deben implementar las subclases
    public abstract double ObtenerTasaCompresion();
    public abstract string Describir();
    public abstract void Reproducir();
}

// Ejercicio 2: ContenidoVisual
abstract class ContenidoVisual : Contenido
{
    private string resolucion;

    public string Resolucion { get { return resolucion; } }

    public ContenidoVisual(string titulo, double duracion, string resolucion)
        : base(titulo, duracion)
    {
        this.resolucion = resolucion;
    }

    public override double ObtenerTasaCompresion()
    {
        if (resolucion.ToUpper().Contains("4K"))
            return 0.6;
        return 0.9;
    }
}

// Ejercicio 3: ContenidoAuditivo
abstract class ContenidoAuditivo : Contenido
{
    private int bitrate;

    public int Bitrate { get { return bitrate; } }

    public ContenidoAuditivo(string titulo, double duracion, int bitrate)
        : base(titulo, duracion)
    {
        this.bitrate = bitrate;
    }

    public override double ObtenerTasaCompresion()
    {
        return 1.0 - ((double)bitrate / 500);
    }
}

// Ejercicio 4: Pelicula
class Pelicula : ContenidoVisual
{
    private string director;

    public string Director
    {
        get { return director; }
    }

    public Pelicula(string titulo, double duracion, string resolucion, string director)
        : base(titulo, duracion, resolucion)
    {
        if (string.IsNullOrWhiteSpace(director) || director.Length < 5)
            this.director = "Desconocido";
        else
            this.director = director;
    }

    public override string Describir()
    {
        return $"PELÍCULA: {Titulo} ({Duracion} minutos)";
    }

    public override void Reproducir()
    {
        Console.WriteLine($"*** INICIO DE PELÍCULA: {Titulo} ***");
        Console.WriteLine("[INFO] Cargando componentes visuales.");
        Console.WriteLine($"[CRÉDITO] Director: {Director}");
        if (Duracion < 60)
            Console.WriteLine("--> Es un cortometraje");
        Console.WriteLine(".");
        Console.WriteLine($"[INFO] Tasa de compresión reportada: {ObtenerTasaCompresion():0.##}");
        Console.WriteLine($"*** REPRODUCCIÓN FINALIZADA: {Titulo} ***\n");
    }
}

// Ejercicio 5: Cancion
class Cancion : ContenidoAuditivo
{
    private string licencia; // "Protegida" o "Libre"

    public string Licencia { get { return licencia; } }

    public Cancion(string titulo, double duracion, int bitrate, string licencia)
        : base(titulo, duracion, bitrate)
    {
        this.licencia = licencia;
    }

    public override string Describir()
    {
        return $"CANCIÓN: {Titulo} ({Duracion} minutos)";
    }

    public override void Reproducir()
    {
        Console.WriteLine($"*** INICIO DE CANCIÓN: {Titulo} ***");
        Console.WriteLine($"[INFO] Bitrate utilizado: {Bitrate} kbps");
        if (Licencia.ToUpper() == "PROTEGIDA")
            Console.WriteLine("¡ADVERTENCIA! Pago de royalties aplicado");
        Console.WriteLine(".");
        Console.WriteLine($"[INFO] Tasa de compresión reportada: {ObtenerTasaCompresion():0.##}");
        Console.WriteLine($"*** REPRODUCCIÓN FINALIZADA: {Titulo} ***\n");
    }
}
// Ejercicio 6: Aplicación de consola
class Biblioteca
{
    private List<Contenido> catalogo = new List<Contenido>();

    public Biblioteca()
    {
        // Contenidos precargados
        catalogo.Add(new Pelicula("Interstellar", 169, "4K", "Christopher Nolan"));
        catalogo.Add(new Pelicula("Feast", 7, "480p", "Patrick Osborne"));
        catalogo.Add(new Pelicula("Nueva Película", 120, "1080p", "Pep"));
        catalogo.Add(new Pelicula("Película Corta", 50, "720p", "Ana"));
        catalogo.Add(new Cancion("Bohemian Rhapsody", 6, 320, "Protegida"));
        catalogo.Add(new Cancion("The House of the Rising Sun", 5, 128, "Libre"));
        catalogo.Add(new Cancion("Canción Nueva", 3, 192, "Protegida"));
        catalogo.Add(new Cancion("Mini Canción", 0.5, 128, "Libre"));
    }

    public void VerCatalogo()
    {
        Console.WriteLine("\nCATÁLOGO: ");
        for (int i = 0; i < catalogo.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {catalogo[i].Describir()}");
        }
        Console.WriteLine();
    }

    public void ReproducirContenido()
    {
        VerCatalogo();
        Console.Write("Seleccione número a reproducir: ");
        if (int.TryParse(Console.ReadLine(), out int opcion) && opcion >= 1 && opcion <= catalogo.Count)
        {
            catalogo[opcion - 1].Reproducir();
        }
        else
        {
            Console.WriteLine("Opción inválida.");
        }
    }

    public void Menu()
    {
        while (true)
        {
            Console.WriteLine("MENÚ: ");
            Console.WriteLine("1. Ver catálogo");
            Console.WriteLine("2. Reproducir contenido");
            Console.WriteLine("3. Salir");
            Console.Write("Seleccione una opción: ");

            string opcion = Console.ReadLine();
            switch (opcion)
            {
                case "1":
                    VerCatalogo();
                    break;
                case "2":
                    ReproducirContenido();
                    break;
                case "3":
                    Console.WriteLine("Gracias por usar la biblioteca digital Unificada ¡Adios!");
                    return;
                default:
                    Console.WriteLine("Opción inválida.\n");
                    break;
            }
        }
    }
}

// Programa principal
class Program
{
    static void Main(string[] args)
    {
        Biblioteca biblioteca = new Biblioteca();
        biblioteca.Menu();
    }
}
