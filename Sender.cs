using System.Text;
using RabbitMQ.Client;

public class Sender
{
    public static async Task SendMessages()
    {
        var factory = new ConnectionFactory { HostName = "localhost" };

        var connection = await factory.CreateConnectionAsync();
        var channel = await connection.CreateChannelAsync();

        await channel.QueueDeclareAsync(queue: "hello",
                                       durable: false,
                                       exclusive: false,
                                       autoDelete: false,
                                       arguments: null);

        string[] messages = {
            "Primeira mensagem",
            "Segunda mensagem",
            "Terceira mensagem",
            "Quarta mensagem",
            "Quinta mensagem"
        };

        foreach (string message in messages)
        {
            var body = Encoding.UTF8.GetBytes(message);

            await channel.BasicPublishAsync(exchange: "",
                                          routingKey: "hello",
                                          basicProperties: null,
                                          body: body);

            Console.WriteLine($" [x] Enviada '{message}'");
            await Task.Delay(1000); // Pausa de 1 segundo
        }

        await channel.CloseAsync();
        await connection.CloseAsync();

        Console.WriteLine(" Todas as mensagens foram enviadas!");
    }
}