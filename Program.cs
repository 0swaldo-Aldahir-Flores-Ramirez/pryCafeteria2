using pryCafeteria2.Cafeteria;
using System.Globalization;

namespace pryCafeteria2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<Bebida> pedido = new List<Bebida>();
            //lista de bebidas calientes    nombre          tamaño   precio temperatura
            pedido.Add(new BebidaCaliente("Cafe Americano", "Mediano", 55f, 90));
            pedido.Add(new BebidaCaliente("Cappuccino", "Chico", 43f, 43));
            pedido.Add(new BebidaCaliente("Chai Latte", "Chico", 35f, 57));
            //lista de bebidas frias    nombre   tamaño  precio cantHielos
            pedido.Add(new BebidaFria("Te helado", "Chico", 50f, 4));
            pedido.Add(new BebidaFria("Agua Fresca", "Grande", 34f, 8));
            pedido.Add(new BebidaFria("Frappe", "Mediano", 65f, 7));

            float total = 0;
            for (int i = 0; i < pedido.Count; i++)
            {
                Console.Write(pedido[i].Preparar() + "\n");
                if (pedido[i] is BebidaCaliente caliente)
                {
                    if (caliente.temperatura >= 88)
                    {                        
                        Console.WriteLine("ADVERTENCIA: ¡Cuidado " + pedido[i].nombre + " muy caliente!");
                    }
                }

                // calcular el total
                total += pedido[i].precio;
            }
            
            Console.WriteLine("\nTOTAL A PAGAR $" + total);
        }
    }
}

