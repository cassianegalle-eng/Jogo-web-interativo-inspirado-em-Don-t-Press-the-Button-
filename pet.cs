public class Pet
{
    public string Nome { get; set; }
    public int Vida { get; set; } = 100;
    public int Fome { get; set; } = 0;
    public int Felicidade { get; set; } = 100;
    public int Sono { get; set; } = 0;


    public Pet(string nome)
    {
        Nome = nome;
    }
    public void MostrarStatus()
    {
        Console.WriteLine();
        Console.WriteLine($"Nome: {Nome}");
        Console.WriteLine($"Vida: {Vida}");
        Console.WriteLine($"Fome: {Fome}");
        Console.WriteLine($"Sono: {Sono}");
        Console.WriteLine($"Felicidade: {Felicidade}");
    }
    public void Alimentar()
    {
        Fome -= 10;
        Sono += 5;
        if (Sono > 100) 
        {Sono = 100;
            Console.WriteLine($"{Nome} está com muito sono, deixe-o dormir!");
            Console.WriteLine(" /\\_/\\");
            Console.WriteLine("( -⹅- )");
            Console.WriteLine("   >💤");
            Vida -= 10;
            if (Vida <= 0)
            {
                Vida = 0;
                Console.WriteLine($"{Nome} morreu de sono... :(");
                Console.WriteLine(" /\\_/\\");
                Console.WriteLine("( x_x )");
                Console.WriteLine("  >💀");
            }
            return;
        }
        if (Fome < 0) Fome = 0;
        Console.WriteLine($"{Nome} foi alimentado ^^ !");
        Console.WriteLine(" /\\_/\\");
        Console.WriteLine("( ^⩊^ )");
        Console.WriteLine("  >🍎<");
        
    }
    public void Dormir()
    {
        Sono -= 30;
        Felicidade-= 30;
        if (Sono < 0) Sono = 0;
        Console.WriteLine($"{Nome} está dormindo ^^ !");
        Console.WriteLine(" /\\_/\\");
        Console.WriteLine("( -⹅- )");
        Console.WriteLine("   >💤");

    }
    public void Acariciar()
    {
        Felicidade += 10;
        Sono += 5;
        if (Felicidade > 100) Felicidade = 100;
        if (Sono >= 100)
        {
            Sono=100;
            Console.WriteLine($"{Nome} está com muito sono, deixe-o dormir!");
            Console.WriteLine(" /\\_/\\");
            Console.WriteLine("( -⹅- )");
            Console.WriteLine("   >💤");
            Vida -= 10;
            if (Vida <= 0)
            {
                Vida = 0;
                Console.WriteLine($"{Nome} morreu de sono... :(");
                Console.WriteLine(" /\\_/\\");
                Console.WriteLine("( x_x )");
                Console.WriteLine("  >💀");
            }
            return;
        }
        Console.WriteLine($"{Nome} está feliz com o carinho ^^ !");
        Console.WriteLine(" /\\_/\\");
        Console.WriteLine("( ^⩊^ )");
        Console.WriteLine("   ><");
    }
    public void Brincar()
    {
        Felicidade += 10;
        Fome +=20;
        Sono += 20;
        if (Felicidade > 100) Felicidade = 100;

        if (Fome >= 100 && Sono >= 100)
        {
            Fome = 100;
            Sono = 100;
            Console.WriteLine($"{Nome} está com muita fome e sono, alimente-o e deixe-o dormir!");
            Console.WriteLine(" /\\_/\\");
            Console.WriteLine("( •⹅• )");
            Console.WriteLine("  >🍽️💤");
            Vida -= 20;
            if (Vida <= 0)
            {
                Vida = 0;
                Console.WriteLine($"{Nome} morreu de fome e sono... :(");
                Console.WriteLine(" /\\_/\\");
                Console.WriteLine("( x_x )");
                Console.WriteLine("  >💀");
            }
            return;
        }
        else if (Fome >= 100)
        {
            Fome = 100;
            Console.WriteLine($"{Nome} está com muita fome, alimente-o!");
            Console.WriteLine(" /\\_/\\");
            Console.WriteLine("( •⹅• )");
            Console.WriteLine("  >🍽️");
            Vida -= 10;
            if (Vida <= 0)
            {
                Vida = 0;
                Console.WriteLine($"{Nome} morreu de fome... :(");
                Console.WriteLine(" /\\_/\\");
                Console.WriteLine("( x_x )");
                Console.WriteLine("  >💀");
            }
            return;
        }
        else if (Sono >= 100)
        {
            Sono = 100;
            Console.WriteLine($"{Nome} está com muito sono, deixe-o dormir!");
            Console.WriteLine(" /\\_/\\");
            Console.WriteLine("( -⹅- )");
            Console.WriteLine("   >💤");
            Vida -= 10;
            if (Vida <= 0)
            {
                Vida = 0;
                Console.WriteLine($"{Nome} morreu de sono... :(");
                Console.WriteLine(" /\\_/\\");
                Console.WriteLine("( x_x )");
                Console.WriteLine("  >💀");
            }
            return;

       
        }
        
        Console.WriteLine($"{Nome} está feliz brincando ^^ !");
        Console.WriteLine(" /\\_/\\");
        Console.WriteLine("( ^⩊^ )");
        Console.WriteLine("   ><");
    }
    
}