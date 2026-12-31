namespace StudentAndBoardingHouse
{
	internal class StudentRental
	{
		public string Name { get; private set; }
		public string Email { get; private set; }
		public int Room { get; private set; }

		public StudentRental(string name, string email, int room)
		{
			Name = name;
			Email = email;
			Room = room;
		}

		public override string ToString()
		{
			return $"{Room}: {Name}, {Email}";
		}
	}
}
