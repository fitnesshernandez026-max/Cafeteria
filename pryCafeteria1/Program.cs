namespace pryCafeteria1
{
    internal class Program
    {
        class Bebida
        {
            private string nombre;
            private string tamaño;
            private double precio;

            public Bebida(string nombre, string tamaño, double precio)
            {
                this.nombre = nombre;
                this.tamaño = tamaño;
                this.precio = precio;
            }

            public void Preparar()
            {
                Console.WriteLine("Preparando un " + nombre + " tamaño " + tamaño + "...");
            }

            public void AplicarDescuento(double porcentaje)
            {
                double descuento = precio * (porcentaje / 100);
                precio = precio - descuento;
            }
            public void MostrarDescripcion()
            {
                Console.WriteLine("Esto es un " + nombre + " de tamaño " + tamaño + " con un costo de $" + precio);
            }
        }
        static void Main(string[] args)
        {
            string nombre;
            string tamaño;
            double precio;

            
            Console.WriteLine("Ingrese el nombre de la bebida 1:");
            nombre = Console.ReadLine();

            Console.WriteLine("Ingrese el tamaño de la bebida 1:");
            tamaño = Console.ReadLine();

            Console.WriteLine("Ingrese el precio de la bebida 1:");
            precio = Convert.ToDouble(Console.ReadLine());

            Bebida bebida1 = new Bebida(nombre, tamaño, precio);

            
            Console.WriteLine("\nIngrese el nombre de la bebida 2:");
            nombre = Console.ReadLine();

            Console.WriteLine("Ingrese el tamaño de la bebida 2:");
            tamaño = Console.ReadLine();

            Console.WriteLine("Ingrese el precio de la bebida 2:");
            precio = Convert.ToDouble(Console.ReadLine());

            Bebida bebida2 = new Bebida(nombre, tamaño, precio);

            Console.WriteLine("\nIngrese el nombre de la bebida 3:");
            nombre = Console.ReadLine();

            Console.WriteLine("Ingrese el tamaño de la bebida 3:");
            tamaño = Console.ReadLine();

            Console.WriteLine("Ingrese el precio de la bebida 3:");
            precio = Convert.ToDouble(Console.ReadLine());

            Bebida bebida3 = new Bebida(nombre, tamaño, precio);

            
            bebida1.AplicarDescuento(10);

            Console.WriteLine("\n--- Preparación de bebidas ---");

            bebida1.Preparar();
            bebida2.Preparar();
            bebida3.Preparar();

            Console.WriteLine("\n--- Descripción de bebidas ---");

            bebida1.MostrarDescripcion();
            bebida2.MostrarDescripcion();
            bebida3.MostrarDescripcion();

            Console.ReadKey();
        }
    }
 
}
