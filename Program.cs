
//Opcion --name
using System.CommandLine;

var rootCommand = new RootCommand("Un programa de ejemplo que saluda a una persona.");

var nameOption = new Option<string>("--name",["El nombre de la persona a saludar."]);

var saludarCommand = new Command("saludar", "Saludar a una Persona")
{
    nameOption
};

saludarCommand.SetAction((parseResult) =>
{
    var name = parseResult.GetValue(nameOption);
    Console.WriteLine($"Hola {name}");
});

return rootCommand.Parse(args).Invoke();
