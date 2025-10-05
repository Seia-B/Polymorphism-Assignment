namespace Polymorphism_Assignment
{
    // Create another class named Employee that inherits from Person // 2. implements the IQuittable interface
    public class Employee : Person, IQuittable
    {
        // Implement the SayName() method in the Employee class 
        public override void SayName()
        {
            Console.WriteLine($"Name: {FirstName} {LastName}"); // Print the full name to the console
        }

        //2. Implement the Quit() method from the IQuittable interface
        public void Quit()
        {
            Console.WriteLine($"{FirstName} {LastName} has handed their resignation letter.");// Print a message indicating the employee has quit
        }
    }
}

