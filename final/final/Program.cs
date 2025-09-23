using System;
using System.IO;

class Program
{
    public static void Main(string[] args)
    {
        int[,] asientos = new int[3, 100];
        int[] preciosNinos = { 30, 58, 50 };
        int[] preciosAdulto = { 45, 60, 70 };
        int[] preciosTerceraEdad = { 25, 30, 35 };
        string[] peliculas = { "Spiderman", "Mufasa", "Sonic" };
        string archivo = "asientos.txt";

        CargarAsientos(asientos, archivo);

        Console.WriteLine("Bienvenido al sistema de cine.");

        int opcion;
        do
        {
            Console.WriteLine("\nMenú Cine:");
            Console.WriteLine("1. Venta de boletos");
            Console.WriteLine("2. Listado por sala");
            Console.WriteLine("3. Película menos vista");
            Console.WriteLine("4. Cancelación de boleto");
            Console.WriteLine("5. Salir");
            Console.Write("Seleccione una opción: ");

            opcion = Convert.ToInt16(Console.ReadLine());

            switch (opcion)
            {
                case 1:
                    VentaBoletos(asientos, preciosNinos, preciosAdulto, preciosTerceraEdad, peliculas);
                    GuardarAsientos(asientos, archivo);
                    break;
                case 2:
                    ListadoPorSala(asientos, peliculas);
                    break;
                case 3:
                    PeliculaMenosVista(asientos, peliculas);
                    break;
                case 4:
                    CancelarBoleto(asientos);
                    GuardarAsientos(asientos, archivo);
                    break;
            }
        } while (opcion != 5);
    }

    public static int SeleccionarSala()
    {
        int sala;
        do
        {
            Console.Write("Seleccione la sala (1-3): ");
            sala = Convert.ToInt16(Console.ReadLine());
        } while (sala < 1 || sala > 3);

        return sala - 1;
    }

    public static int SeleccionarAsiento()
    {
        int asiento;
        do
        {
            Console.Write("Seleccione el asiento (1-100): ");
            asiento = Convert.ToInt16(Console.ReadLine());
        } while (asiento < 1 || asiento > 100);

        return asiento - 1;
    }

    public static void VentaBoletos(int[,] asientos, int[] preciosNinos, int[] preciosAdulto, int[] preciosTerceraEdad, string[] peliculas)
    {
        int sala = SeleccionarSala();
        int asiento = SeleccionarAsiento();

        if (asientos[sala, asiento] != 0)
        {
            Console.WriteLine("Asiento ya ocupado.");
            return;
        }

        Console.Write("Tipo de boleto (1: Niño, 2: Adulto, 3: 3ra Edad): ");
        int tipo = Convert.ToInt16(Console.ReadLine());

        if (tipo < 1 || tipo > 3)
        {
            Console.WriteLine("Tipo de boleto inválido.");
            return;
        }

        int precio = tipo == 1 ? preciosNinos[sala] : tipo == 2 ? preciosAdulto[sala] : preciosTerceraEdad[sala];
        asientos[sala, asiento] = precio;

        Console.WriteLine($"Boleto vendido para {peliculas[sala]}, asiento {asiento + 1}, costo ${precio}.");
    }

    public static void ListadoPorSala(int[,] asientos, string[] peliculas)
    {
        for (int i = 0; i < 3; i++)
        {
            int totalRecaudado = 0, ocupados = 0;
            for (int j = 0; j < 100; j++)
            {
                if (asientos[i, j] > 0)
                {
                    totalRecaudado += asientos[i, j];
                    ocupados++;
                }
            }
            Console.WriteLine($"Sala {i + 1} - {peliculas[i]}: Recaudado ${totalRecaudado}, Ocupados {ocupados} asientos.");
        }
    }

    public static void PeliculaMenosVista(int[,] asientos, string[] peliculas)
    {
        int[] ocupados = new int[3];
        int menosVistos = 0;
        int minBoletos = int.MaxValue;

        for (int i = 0; i < 3; i++)
        {
            ocupados[i] = 0;
            for (int j = 0; j < 100; j++)
            {
                if (asientos[i, j] > 0)
                {
                    ocupados[i]++;
                }
            }
            if (ocupados[i] < minBoletos)
            {
                minBoletos = ocupados[i];
                menosVistos = i;
            }
        }

        Console.WriteLine($"La película menos vista es {peliculas[menosVistos]} con {ocupados[menosVistos]} boletos vendidos.");
    }

    public static void CancelarBoleto(int[,] asientos)
    {
        int sala = SeleccionarSala();
        int asiento = SeleccionarAsiento();

        if (asientos[sala, asiento] == 0)
        {
            Console.WriteLine("No hay boleto en este asiento.");
        }
        else
        {
            asientos[sala, asiento] = 0;
            Console.WriteLine("Boleto cancelado correctamente.");
        }
    }

    public static void GuardarAsientos(int[,] asientos, string archivo)
    {
        using (StreamWriter writer = new StreamWriter(archivo))
        {
            for (int i = 0; i < 3; i++)
            {
                for (int j = 0; j < 100; j++)
                {
                    writer.Write(asientos[i, j] + (j < 99 ? "," : ""));
                }
                writer.WriteLine();
            }
        }
        Console.WriteLine("Estado guardado correctamente.");
    }

    public static void CargarAsientos(int[,] asientos, string archivo)
    {
        if (!File.Exists(archivo)) return;

        try
        {
            string[] lineas = File.ReadAllLines(archivo);
            for (int i = 0; i < 3; i++)
            {
                string[] valores = lineas[i].Split(',');
                for (int j = 0; j < 100; j++)
                {
                    asientos[i, j] = int.Parse(valores[j]);
                }
            }
            Console.WriteLine("Estado cargado correctamente.");
        }
        catch
        {
            Console.WriteLine("Error al cargar los datos.");
        }
    }
}
