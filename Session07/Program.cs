namespace Session07
{
    internal class Program
    {
        static void Main(string[] args)
        {
            PhoneBook note = new PhoneBook(3);

            note.AddPerson(0, "Ahmed", 0111111111);
            note.AddPerson(1, "Ali", 01222222222);
            note.AddPerson(2, "Khaled", 0155555555);

            Console.WriteLine(note[2]);
        }
    }
}
