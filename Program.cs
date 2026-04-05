
using System.CommandLine;

var nameOption = new Option<string>(name: "--name")
{
    Description = "El nombre de la persona a saludar."
};

var saludarCommand = new Command("saludar", "Saluda a alguien")
{
    nameOption
};

var despedirseCommand = new Command("despedirse", "Despedirse de alguien")
{
    nameOption
};

saludarCommand.SetAction(async (parseResult, cancellationToken) =>
{
    var name = parseResult.GetValue(nameOption) ?? "Mundo";
    Console.WriteLine($"Hola, {name}! 👋");
});

despedirseCommand.SetAction(async (parseResult, cancellationToken) =>
{
    var name = parseResult.GetValue(nameOption) ?? "Mundo";
    Console.WriteLine($"Hasta luego, {name}! 👋");
});

var rootCommand = new RootCommand("CLI PARA SALUDAR O DESPEDIRSE DE PERSONAS")
{
    saludarCommand,
    despedirseCommand
};

return await rootCommand.Parse(args).InvokeAsync();