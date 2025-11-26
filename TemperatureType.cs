namespace ParprogrammeringUke2;

public class TemperatureType {
    
    public double Plus {get; set;}
    
    public double Dividend {get; set;}
    
    public double Divisor {get; set;}

    public TemperatureType(double plus = 0, double dividend = 1, double divisor = 1) {
        Plus = plus;
        Dividend = dividend;
        Divisor = divisor;
    }

    public double Convert(TemperatureType from, double value) {
        double temp = (value + from.Plus) * from.Dividend / from.Divisor;

        return (temp * Divisor / Dividend) - Plus;
    }

    public static TemperatureType Celsius = new TemperatureType(0, 1, 1); // celsius
    public static TemperatureType Kelvin = new TemperatureType(-273.15, 1, 1); // (celsius - 273.15 ) * 1
    public static TemperatureType Fahrenheit = new TemperatureType(-32, 5, 9); // (celsius - 32) * 5/9
    public static TemperatureType Rankie = new TemperatureType(-491.67, 5, 9); // (celsius - 32) * 5/9
}