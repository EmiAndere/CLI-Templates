
using System.CommandLine;

var nameOption = new Option<string>(name: "--name")
{
    Description = "El nombre de la persona a saludar."
};

var saludarCommand = new Command("saludar", "Saluda a alguien")
{
    nameOption
};

saludarCommand.SetAction(async (parseResult, cancellationToken) =>
{
    var name = parseResult.GetValue(nameOption) ?? "Mundo";
    Console.WriteLine($"Hola, {name}! 👋");
});

var rootCommand = new RootCommand("CLI PARA SALUDAR PERSONAS")
{
    saludarCommand
};

return await rootCommand.Parse(args).InvokeAsync();