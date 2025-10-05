namespace Polymorphism_Assignment
{
    public abstract class Person // create an abstract class called Person with two properties : FirstName and LastName
    {

        public string FirstName { get; set; } // Property to store the first name
        public string LastName { get; set; } // Property to store the last name

        // Declare an abstract method called SayName() it means that any non-abstract class that inherits from Person must implement this method
        public abstract void SayName(); // Abstract method to be implemented by derived classes
    }
}