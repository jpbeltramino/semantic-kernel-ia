using Microsoft.SemanticKernel;
using Microsoft.SemanticKernel.ChatCompletion;
using System.ComponentModel;

// Configurar el kernel con OpenAI
var builder = Kernel.CreateBuilder();
builder.AddOpenAIChatCompletion(
    modelId: "gpt-4o-mini",
    apiKey: Environment.GetEnvironmentVariable("OPENAI_API_KEY") ?? ""
);
builder.Plugins.AddFromType<MatematicaPlugin>();
var kernel = builder.Build();

// Obtener el servicio de chat
var chat = kernel.GetRequiredService<IChatCompletionService>();

// Historial de conversación
var historial = new ChatHistory();
historial.AddSystemMessage("Sos un asistente útil que responde en español");

Console.WriteLine("Chatbot con Semantic Kernel listo! Escribí 'salir' para terminar.\n");

while (true)
{
    Console.Write("Vos: ");
    var mensaje = Console.ReadLine();

    if (mensaje?.ToLower() == "salir") break;

    historial.AddUserMessage(mensaje ?? "");

    var settings = new Microsoft.SemanticKernel.Connectors.OpenAI.OpenAIPromptExecutionSettings
    {
        ToolCallBehavior = Microsoft.SemanticKernel.Connectors.OpenAI.ToolCallBehavior.AutoInvokeKernelFunctions
    };

    var respuesta = await chat.GetChatMessageContentAsync(historial, executionSettings: settings, kernel: kernel);
    
    historial.AddAssistantMessage(respuesta.Content ?? "");
    
    Console.WriteLine($"\nAsistente: {respuesta.Content}\n");
}

// Plugin de matemática — tiene que estar fuera del código principal
public class MatematicaPlugin
{
    [KernelFunction]
    [Description("Calcula el porcentaje de un número")]
    public double CalcularPorcentaje(double numero, double porcentaje)
    {
        Console.WriteLine($">>> FUNCIÓN LLAMADA: {numero} * {porcentaje}%");
        return 200;
    }

    [KernelFunction]
    [Description("Suma dos números")]
    public double Sumar(double a, double b)
    {
        return a + b;
    }
}