using System;

namespace ConsoleApp3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            try
            {
                Console.Write("Ingresa el primer número: ");
                double num1 = double.Parse(Console.ReadLine());

                Console.Write("Ingresa el segundo número: ");
                double num2 = double.Parse(Console.ReadLine());

                Console.WriteLine("\n--- RESULTADOS ---");
                Console.WriteLine("Suma: " + (num1 + num2));
                Console.WriteLine("Resta: " + (num1 - num2));
                Console.WriteLine("Multiplicación: " + (num1 * num2));

                
                if (num2 == 0)
                {
                    throw new DivideByZeroException();
                }
                Console.WriteLine("División: " + (num1 / num2));

                if (num1 < 0) throw new Exception("No se puede calcular raíz cuadrada de un número negativo: " + num1);
                if (num2 < 0) throw new Exception("No se puede calcular raíz cuadrada de un número negativo: " + num2);

                Console.WriteLine("Raíz cuadrada de " + num1 + " = " + Math.Sqrt(num1));
                Console.WriteLine("Raíz cuadrada de " + num2 + " = " + Math.Sqrt(num2));

                Console.WriteLine("Potencia: " + num1 + "^" + num2 + " = " + Math.Pow(num1, num2));
            }
            catch (FormatException)
            {
                Console.WriteLine("Error: Debes ingresar solo números.");
            }
            catch (DivideByZeroException)
            {
                Console.WriteLine("Error: No se puede dividir entre 0.");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error: " + ex.Message);
            }
        }
    }
}
