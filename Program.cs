using ParprogrammeringUke2;

static string Question(string question) {
    Console.Write(question + " ");
    return Console.ReadLine()!;
}

Console.Clear();

fromquestion:

ITemperatureType? tempTypeFrom = Question("Hva skal du konvertere fra? (Celsius, Fahrenheit eller Kelvin)").ToLower() switch
{
    "celsius" => TemperatureType.Celsius,
    "kelvin" => TemperatureType.Kelvin,
    "fahrenheit" => TemperatureType.Fahrenheit,
    "rankie" => TemperatureType.Rankie,
    "reaumur" => TemperatureType.Reaumur,
    "rømar" => TemperatureType.Romar,
    "newton" => TemperatureType.Newton,
    "c" => TemperatureType.Celsius,
    "k" => TemperatureType.Kelvin,
    "f" => TemperatureType.Fahrenheit,
    "r" => TemperatureType.Rankie,
    "re" => TemperatureType.Reaumur,
    "d" => TemperatureType.Dle,
    "ø" => TemperatureType.Romar,
    "n" => TemperatureType.Newton,
    _ => null
};

if (tempTypeFrom == null) {
    Console.WriteLine("Invalid Input");
    goto fromquestion;
}


toquestion:

ITemperatureType? tempTypeTo = Question("Skal du konvertere til Celsius, Fahrenheit eller Kelvin?").ToLower() switch
{
    "celsius" => TemperatureType.Celsius,
    "kelvin" => TemperatureType.Kelvin,
    "fahrenheit" => TemperatureType.Fahrenheit,
    "rankie" => TemperatureType.Rankie,
    "reaumur" => TemperatureType.Reaumur,
    "rømar" => TemperatureType.Romar,
    "newton" => TemperatureType.Newton,
    "c" => TemperatureType.Celsius,
    "k" => TemperatureType.Kelvin,
    "f" => TemperatureType.Fahrenheit,
    "r" => TemperatureType.Rankie,
    "re" => TemperatureType.Reaumur,
    "d" => TemperatureType.Dle,
    "ø" => TemperatureType.Romar,
    "n" => TemperatureType.Newton,
    _ => null
};

if (tempTypeTo == null) {
    Console.WriteLine("Invalid Input");
    goto toquestion;
}

ValueTask:
string rawNumber = Question("Verdi:");

if (!double.TryParse(rawNumber, out double number)) {
    Console.WriteLine("Invalid Input");
    goto ValueTask;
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
Console.WriteLine("");
goto fromquestion;