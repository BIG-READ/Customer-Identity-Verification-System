//CUSTOM EQUALITY (ADVANCED BUT USEFUL) where by i can teach my own class how to compare two objects
//Project title: Customer Identity Verification System
//Goal; We'll simulate how backend system checks if two customer recores are the same by compairing their ID , email, or name
//At the end of this concept is should be able to learn: 
//1. Equalty of primitive tyepe(int, string)
//2. Reference vs value equality for objects // i do this instead
//3. Overriding .Equals() and GetHashCode() // i didnot later do this
//4. How equality matters in backend systems(e.g Login, record matching)

//There are two modern way for this project that teaches the equality nd defined the equal identification in oder to avoid it 
using System; // THIS IS USING RECORD TYPES FOR THE MODERN APPROACH

record Customer(int Id, string Email, string FullName) { }
//REcord automatically generates construtor, ToString(), Equals() and GetHashCode() and Deconstructor
class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("== Customer Identity Verification System (Modern Record Version) ==\n");

        //Let create two customers 
        Customer customer1 = new Customer(1, "abdulsalamadewole1@gmail.com", "Salami Ridwon");
        Customer customer2 = new Customer(2, "abdulsalamadewole1@gmail.com", "Adewole. A");

       
        // Compare Primitive Types 
        Console.WriteLine("Checking Customer IDs: ");
        Console.WriteLine(customer1.Id == customer2.Id ? "Same ID" : "Different ID");

        //Checking the entire objects (records automatically compare all properties)
        Console.WriteLine("Checking if both customers are the same: ");
        Console.WriteLine(customer1 == customer2 ? $"{customer1.FullName} and {customer2.FullName} are the same customer" : $"{customer1.FullName} and {customer2.FullName} are not the same");

        Console.WriteLine();

        //Reference Comparison
        Console.WriteLine("Checking memory Reference: ");
        Console.WriteLine(ReferenceEquals(customer1, customer2)? "Same object in memory" : "Different objects in memory");

        Console.WriteLine("\nProgram finished safely");
    }
}

