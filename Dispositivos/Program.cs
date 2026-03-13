List<Dispositivo> dispositivos = new List<Dispositivo>();
Console.Write("¿Cuántos dispositivos desea registrar?: ");
int cantidad =int.Parse(Console.ReadLine());
if(cantidad > 0)
{
    for(int i = 0; i < cantidad; i++)
    {
        Dispositivo dis = new Dispositivo();
        Console.WriteLine($"\tDispositivo {i+1}");
        Console.Write("Ingrese el nombre: ");
        dis.Nombre = Console.ReadLine();
        Console.Write("Ingrese el rendimiento 1: ");
        dis.Rendimiento1=double.Parse(Console.ReadLine());
        if (dis.Rendimiento1 >= 0 && dis.Rendimiento1 <= 100)
        {
            Console.Write("Ingrese el rendimiento 2: ");
            dis.Rendimiento2 = double.Parse(Console.ReadLine());
            if (dis.Rendimiento2 >= 0 && dis.Rendimiento2 <= 100)
            {
                Console.Write("Ingrese el rendimiento 3: ");
                dis.Rendimiento3 = double.Parse(Console.ReadLine());
                if(dis.Rendimiento3>=0&&dis.Rendimiento3 <= 100)
                {
                    dispositivos.Add(dis);
                }
                else
                {
                    Console.WriteLine("Excedio el limite de 0 a 100");
                    i--;
                }
            }
            else
            {
                Console.WriteLine("Excedio el limite de 0 a 100");
                i--;
            }
        }
        else
        {
            Console.WriteLine("Excedio el limite de 0 a 100");
            i--;
        }
    }
    double sumaTotal = 0;
    Dispositivo mejor = dispositivos[0];
    foreach(Dispositivo dis in dispositivos)
    {
        dis.MostrarInformacion();
        sumaTotal += dis.CalcularPromedio();
        if(dis.CalcularPromedio() > mejor.CalcularPromedio())
        {
            mejor = dis;
        }
    }
    Console.WriteLine($"El promedio general es: {sumaTotal/dispositivos.Count:F2}");
    Console.WriteLine("Dispositivo con mejor rendimiento: ");
    mejor.MostrarInformacion();
}
class Dispositivo
{
    public string Nombre;
    public double Rendimiento1;
    public double Rendimiento2;
    public double Rendimiento3;

    public double CalcularPromedio()
    {
        return (Rendimiento1+ Rendimiento2+Rendimiento3)/3;
    }
    public string ObtenerEstado()
    {
        if (CalcularPromedio() >= 80) return "Óptimo";
        else return "Necesita Mantenimiento";
    }
    public void MostrarInformacion()
    {
        Console.WriteLine($"Nombre: {Nombre} | Promedio: {CalcularPromedio():F2} | Estado: {ObtenerEstado()}");
    }
}