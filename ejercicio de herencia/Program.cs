// See https://aka.ms/new-console-template for more information
Perro miPerro = new Perro();
miPerro.Nombre = "Firulais";
miPerro.Tamano = "grande";

miPerro.Comer();

miPerro.Ladrar();
Gallina miGallina = new Gallina();
miGallina.Nombre = "cuculeca";
miGallina.Tamano = "mediano";
miGallina.Comer();
miGallina.Canta();
POllito miPOllito= new POllito();
miPOllito.Nombre = "lalo";
miPOllito.Tamano = "pequeño";
miPOllito.Comer();
miPOllito.juega();
public class Animal
{
    public string Nombre { get; set; }

    public void Comer()
    {
        Console.WriteLine($"{Nombre} está comiendo.");
    }
    public string Tamano { get; set; }
    public void Tamaño()
    {
        Console.WriteLine($"{Nombre} es el tamaño.");
    }
}


public class Perro : Animal
{
    public void Ladrar()
    {
        Console.WriteLine($"{Nombre} está ladrando.");
    }
}
public class Gallina : Animal
{
    public void Canta()
    {
        Console.WriteLine($"{Nombre} está Cantando.");
    }
}
public class POllito:Gallina
{
    public void juega ()
    {
        Console.WriteLine($"{Nombre} está jugando.");
    }
}


