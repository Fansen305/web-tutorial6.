using System;

public class Car
{
    // Data members (fields)
    private string _make;
    private readonly string _model;
    private readonly string _colour;
    private readonly string _registrationNumber;

    // User-defined constructor: initialize data members via parameters
    public Car(string make, string model, string colour, string registrationNumber)
    {
        _make = make ?? string.Empty;
        _model = model ?? string.Empty;
        _colour = colour ?? string.Empty;
        _registrationNumber = registrationNumber ?? string.Empty;
    }

    // Read-only properties for registration (and other read-only properties)
    public string Registration => _registrationNumber;
    public string Model => _model;
    public string Colour => _colour;

    // Property for make: allow setting only when a "non-empty value" is provided
    public string Make
    {
        get => _make;
        set
        {
            // Update only when a non-whitespace value is provided; otherwise ignore
            if (!string.IsNullOrWhiteSpace(value))
            {
                _make = value;
            }
        }
    }

    // Method: output car data as a string
    public string ToInfoString()
    {
        return $"Make: {Make}, Model: {Model}, Colour: {Colour}, Registration: {Registration}";
    }

    // Demo
    public static void Main()
    {
        var car = new Car("Toyota", "Corolla", "White", "SGX1234A");
        Console.WriteLine(car.ToInfoString());

        car.Make = "";            // Invalid write (ignored)
        Console.WriteLine(car.ToInfoString());

        car.Make = "Honda";       // Valid write
        Console.WriteLine(car.ToInfoString());

        // Read-only property cannot be set: car.Registration = "NEW"; // Compile error
    }
}
