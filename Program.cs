Console.WriteLine("Digite o nome do seu pet: ");
string nome = Console.ReadLine() ?? string.Empty;
Pet pet = new Pet(nome);
Console.WriteLine($"Seu pet {pet.Nome} foi criado com sucesso!");
pet.MostrarStatus();
while (pet.Vida > 0)
{
    Console.WriteLine("O que você deseja fazer?");
    Console.WriteLine("1 - Alimentar");
    Console.WriteLine("2 - Brincar");
    Console.WriteLine("3 - Mostrar Status");
    Console.WriteLine("4 - Fazer Carinho");
    Console.WriteLine("5 - Dormir");
    Console.WriteLine("6 - Sair");
    string opcao = Console.ReadLine() ?? string.Empty;
    switch (opcao)
    {
        case "1":
            pet.Alimentar();
            break;
        case "2":
            pet.Brincar();
            break;
        case "3":
            pet.MostrarStatus();
            break;
        case "4":
            pet.Acariciar();
            break;
        case "5":
            pet.Dormir();
            break;
        case "6":
            Console.WriteLine("Saindo do jogo...");
            return;
        default:
            Console.WriteLine("Opção inválida!");
            break;
    }
    Console.WriteLine("Pressione ENTER para continuar...");
    Console.ReadLine();
    Console.Clear();
}
