namespace Polymorphism_Assignment
{
    class Program
    {
        static void Main(string[] args)
        {
            //Instantiate an Employee object with FirstName "Sample" and LastName "Student".
            Employee employee = new Employee
            { FirstName = "Sample", LastName = "Student" };
            // Call the SayName() method on the Employee object.
            employee.SayName(); // Output: Name: Sample Student

            //3.Use Polymorphism to create an object of type IQuittable and call the Quit() method on it. Employee implements IQuittable so it can be assigned to an IQuittable variable.
            IQuittable quitter = new Employee { FirstName = "Sample", LastName = "Student" };
            quitter.Quit(); // call the Quit() method on the interface // Output: Sample Student has handed their resignation letter.

            //Keep the console window open
            Console.ReadLine();
        }
    }
}