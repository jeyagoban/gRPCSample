using Grpc.Net.Client;
using gRPC_Server;

namespace gRPC_Client
{
    public class Worker(ILogger<Worker> logger) : BackgroundService
    {
        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                using var channel = GrpcChannel.ForAddress("https://localhost:7246");
                var client = new Order.OrderClient(channel);

                var orerResponse = await client.PlaceOrderAsync(
                    new OrderRequest 
                    { 
                        ProductId = new Random().Next(1, 5),
                        Quantity = 4
                    });
                
                logger.LogInformation("Order placed with order {id}", orerResponse.OrderId);

                await Task.Delay(1000, stoppingToken);
            }
        }
    }
}
