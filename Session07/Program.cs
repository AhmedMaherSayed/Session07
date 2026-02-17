namespace Session07
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Indexers
            //PhoneBook note = new PhoneBook(3);

            //note.AddPerson(0, "Ahmed", 0111111111);
            //note.AddPerson(1, "Ali", 01222222222);
            //note.AddPerson(2, "Khaled", 0155555555);

            //Console.WriteLine(note[2]); 
            #endregion

            #region Interfaces
            //var car = new Car();
            //car.MoveForward();
            //car.MoveBackward();
            //Console.WriteLine("AirPlane:");
            //var airplane = new Airplane();
            //airplane.MoveForward();
            //airplane.MoveBackward();
            //airplane.MoveUp();
            //airplane.MoveDown(); 
            #endregion

            #region Binding
            var child = new Child(1, 2, 3);

            Console.WriteLine(child.Product());
            Console.WriteLine(child.ToString());
            #endregion

            bool isConverted = false;
            if (!isConverted)
        }
    }
}
