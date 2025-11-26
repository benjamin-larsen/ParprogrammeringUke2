namespace ParprogrammeringUke2;

interface ITemperatureType
{
    double ConvertToC(double value);
    double ConvertFromC(double value);
    public double Convert(ITemperatureType from, double value)
    {
        //double temp = (value + from.Plus) * from.Dividend / from.Divisor;

        //return (temp * Divisor / Dividend) - Plus;
        double temp = from.ConvertToC(value);

        return this.ConvertFromC(temp);
    }

}



public class TemperatureType : ITemperatureType {
    public double Plus {get; set;}
    
    public double Dividend {get; set;}
    
    public double Divisor {get; set;}

    public TemperatureType(double plus = 0, double dividend = 1, double divisor = 1) {
        Plus = plus;
        Dividend = dividend;
        Divisor = divisor;
    }



    double ITemperatureType.ConvertToC(double value)
    {
        double temp = (value + Plus) * Dividend / Divisor;
        return temp;
    }
    double ITemperatureType.ConvertFromC(double value)
    {
        double temp = (value * Divisor / Dividend) - Plus;
        return temp;
    }




    public static TemperatureType Celsius = new TemperatureType(0, 1, 1); // celsius
    public static TemperatureType Kelvin = new TemperatureType(-273.15, 1, 1); // (celsius - 273.15 ) * 1
    public static TemperatureType Fahrenheit = new TemperatureType(-32, 5, 9); // (celsius - 32) * 5/9
    public static TemperatureType Rankie = new TemperatureType(-491.67, 5, 9); // (celsius - 32) * 5/9
    public static TemperatureType Reaumur = new TemperatureType(0, 5, 4); // (celsius - 32) * 5/9
    public static Dle Dle = new Dle();
    public static Romar Romar = new Romar();
    public static Newton Newton = new Newton();
}

public class Dle : ITemperatureType
{
    double ITemperatureType.ConvertToC(double value)
    {
        double temp = 100 - (value * 2 / 3);
        return temp;
    }
    double ITemperatureType.ConvertFromC(double value)
    {
        double temp = (100 - value) * 3 / 2;
        return temp;
    }
}

public class Romar : ITemperatureType
{
    double ITemperatureType.ConvertToC(double value)
    {
        double temp = (value - 7.5) * 40 / 21;
        return temp;
    }
    double ITemperatureType.ConvertFromC(double value)
    {
        double temp = (value * 21 / 40) + 7.5;
        return temp;
    }
}

public class Newton : ITemperatureType
{
    double ITemperatureType.ConvertToC(double value)
    {
        double temp = value * 100 / 33;
        return temp;
    }
    double ITemperatureType.ConvertFromC(double value)
    {
        double temp = value * 33 / 100;
        return temp;
    }
}