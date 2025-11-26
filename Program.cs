using ParprogrammeringUke2;

static string Question(string question) {
    Console.Write(question + " ");
    return Console.ReadLine()!;
}

Console.Clear();

TemperatureType? tempTypeFrom = Question("Hva skal du konvertere fra? (Celsius, Fahrenheit eller Kelvin)").ToLower() switch {
    "celsius" => TemperatureType.Celsius,
    "kelvin" => TemperatureType.Kelvin,
    "fahrenheit" => TemperatureType.Fahrenheit,
    "rankie" => TemperatureType.Rankie,
    "c" => TemperatureType.Celsius,
    "k" => TemperatureType.Kelvin,
    "f" => TemperatureType.Fahrenheit,
    "r" => TemperatureType.Rankie,
    _ => null
};

if (tempTypeFrom == null) {
    Console.WriteLine("Invalid Input");
    return;
}

TemperatureType? tempTypeTo = Question("Skal du konvertere til Celsius, Fahrenheit eller Kelvin?").ToLower() switch {
    "celsius" => TemperatureType.Celsius,
    "kelvin" => TemperatureType.Kelvin,
    "fahrenheit" => TemperatureType.Fahrenheit,
    "rankie" => TemperatureType.Rankie,
    "c" => TemperatureType.Celsius,
    "k" => TemperatureType.Kelvin,
    "f" => TemperatureType.Fahrenheit,
    "r" => TemperatureType.Rankie,
    _ => null
};

if (tempTypeTo == null) {
    Console.WriteLine("Invalid Input");
    return;
}

string rawNumber = Question("Verdi:");

if (!double.TryParse(rawNumber, out double number)) {
    Console.WriteLine("Invalid Input");
    return;
}

if (tempTypeFrom == tempTypeTo) {
    Console.WriteLine($"Resultat: {number.ToString("F3")}");
}
else {
    Console.WriteLine($"Resultat: {tempTypeTo.Convert(tempTypeFrom, number).ToString("F3")}");
}

/*
 * kelvin - celsius
 * celsius - kelvin
 * kelvin - fahrenheit
 * fahrenheit - kelvin
 */

if (tempTypeFrom == TemperatureType.Kelvin) {
    if (tempTypeTo == TemperatureType.Celsius) {}
    if (tempTypeTo == TemperatureType.Fahrenheit) {}
}