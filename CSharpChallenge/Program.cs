using CSharpChallenge.Models;
namespace Program;

class Program
{
    public static void Main() { 
        decimal initialPrice = 0;
        decimal priceByHour = 0;
        Console.WriteLine("Add a initial price: ");
        initialPrice = Convert.ToDecimal(Console.ReadLine());
        Console.WriteLine("Add a price by hour: ");
        priceByHour = Convert.ToDecimal(Console.ReadLine());

        Parking parking = new Parking(initialPrice, priceByHour);

        bool condition = true;

        while (condition) {
            Console.Clear();
            Console.Write("\n1. Register Vehicle\n2. Remove Vehicle\n3. List Vehicle\n4. Close\nOption: ");
            if (int.TryParse(Console.ReadLine(), out int option)) {
                switch (option) {
                    case 1: parking.AddVehicle();
                        break;
                    case 2: parking.RemoveVehicle();
                        break;
                    case 3: parking.ShowVehicles();
                        break;
                    case 4: condition = false;
                        break;
                    default: Console.WriteLine("Option not listed!");
                        break;
                }
            }
            Console.WriteLine("Press any key to continue");
            Console.ReadLine();
        }
    }
}