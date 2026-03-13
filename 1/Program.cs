class Program
{
    static void Main()
    {
        List<Device> devices = new List<Device>();
        Console.WriteLine("¿Cuántos dispositivos quiere ingresar?");
        int amount = int.Parse(Console.ReadLine());
        for (int i = 0; i < amount; i++)
        {
            Device d = new Device();
            Console.WriteLine($"Ingrese nombre del dispsitivo {i + 1}: ");
            d.Name = Console.ReadLine();
            Console.WriteLine("Ingrese resultado de la prueba 1: ");
            d.TestResult1 = double.Parse(Console.ReadLine());
            Console.WriteLine("Ingrese resultado de la prueba 2: ");
            d.TestResult2 = double.Parse(Console.ReadLine());
            Console.WriteLine("Ingrese resultado de la prueba 3: ");
            d.TestResult3 = double.Parse(Console.ReadLine());
            devices.Add(d);
        }

        Device bestPerformance = devices[0];
        double totalPerformance = 0;
        foreach (Device d in devices)
        {
            d.ShowInformation();
            totalPerformance += d.CalculatePerformance();
            if (d.CalculatePerformance() > bestPerformance.CalculatePerformance())
            {
                bestPerformance = d;
            }
        }
        Console.WriteLine($"Promedio general de rendimiento: {totalPerformance / devices.Count :F2}");
        Console.WriteLine($"Dispositivo con mayor rendimiento: {bestPerformance.Name}");
    }
}

class Device
{
    public string Name;
    public double TestResult1;
    public double TestResult2;
    public double TestResult3;

    public double CalculatePerformance()
    {
        return (TestResult1 + TestResult2 + TestResult3) / 3;
    }
    public string DeviceStatus()
    {
        return CalculatePerformance() < 80 ? "Necesita mantenimiento." : "No necesita mantenimiento.";
    }

    public void ShowInformation()
    {
        Console.WriteLine($"Nombre del dispositivo: {Name} | Promedio resultado de rendimiento: {CalculatePerformance():F2} | Estado del dispositivo: {DeviceStatus()}");
    }
}

