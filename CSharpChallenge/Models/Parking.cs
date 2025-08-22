using Program;
using System.Text.RegularExpressions;

namespace CSharpChallenge.Models;
public class Parking 
{
    private List<string> vehicles = new List<string>();
    private decimal initialPrice = 0;
    private decimal priceByHour = 0;

    public Parking (decimal initialPrice, decimal priceByHour)
    {
        this.initialPrice = initialPrice;
        this.priceByHour = priceByHour;
    }
    public void AddVehicle()
    {
        Console.Write("Add the vehicle plate: ");
        string plate = Console.ReadLine()?.ToUpper();
        string pattern = @"^[A-Z]{3}\d[A-Z]\d{2}$";
        if (Regex.IsMatch(plate, pattern)) {
            vehicles.Add(plate);
            Console.WriteLine("Vehicle registered!");
        } else {
            Console.WriteLine("Format is not correct!");
        }
    }  
    public void RemoveVehicle()
    {
        int hours = 0;
        Console.Write("How many hours the vehicle was parked?: ");
        hours = Convert.ToInt32(Console.ReadLine());
        Console.Write("Remove the vehicle plate: ");
        string plate = Console.ReadLine();
        vehicles.Remove(plate);
        Console.WriteLine($"Vehicle Plate: {plate}, Price after removing: {initialPrice + priceByHour * hours}");
    }
    public void ShowVehicles()
    {
        if (vehicles == null){
            Console.WriteLine("No vehicles available!");
        } else {
            foreach (string plate in vehicles)
            { Console.WriteLine(plate); }
        }
    }
}
