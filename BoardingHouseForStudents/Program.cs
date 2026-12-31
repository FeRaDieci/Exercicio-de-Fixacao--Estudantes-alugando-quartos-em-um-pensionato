using StudentAndBoardingHouse;

StudentRental[] rooms = new StudentRental[10];

Console.Write("Quantos estudantes vão alugar quartos? Há quartos para até dez estudantes. ");
int.TryParse(Console.ReadLine(), out int students);

while (!(students >= 1 && students <= 10))
{
	Console.WriteLine("\nNão é possível ter menos que 1 aluno e nem tem quartos para mais de 10. Tente novamente");
	Console.Write("Quantos estudantes vão alugar quartos ? Há quartos para até dez estudantes. ");
	int.TryParse(Console.ReadLine(), out students);
}

for (int i = 1; i <= students; i++)
{
	Console.WriteLine($"\nAluguel #{i}:");

	Console.Write("Nome do estudante: ");
	string? name = Console.ReadLine();
	while (string.IsNullOrWhiteSpace(name))
	{
		Console.WriteLine("\nNão é possível o estudante não ter nome. Tente novamente");
		Console.Write("Nome do estudante: ");
		name = Console.ReadLine();
	}

	Console.Write("Email do estudante: ");
	string? email = Console.ReadLine();
	while (string.IsNullOrWhiteSpace(email))
	{
		Console.WriteLine("\nO email do estudante não pode ser vazio. Tente novamente");
		Console.Write("Email do estudante: ");
		email = Console.ReadLine();
	}

	Console.Write("Quarto (1 a 10): ");
	int.TryParse(Console.ReadLine(), out int room);
	while (!(room >= 1 && room <= 10))
	{
		Console.WriteLine("\nNão é possível alugar um quarto com numeração fora do escopo de 1 a 10. Tente novamente");
		Console.Write("Quarto (1 a 10): ");
		int.TryParse(Console.ReadLine(), out room);
	}

	rooms[room - 1] = new StudentRental(name, email, room);
}

Console.WriteLine("\nQuartos ocupados:");
for (int i = 0; i < rooms.Length; i++)
{
	if (rooms[i] != null)
	{
		Console.WriteLine(rooms[i]);
	}
}
