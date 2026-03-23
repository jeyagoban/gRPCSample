using Grpc.Core;    

namespace gRPC_Server.Services;

public class OrderService(ILogger<OrderService> logger) : Order.OrderBase
{
    public override Task<OrderResponse> PlaceOrder(OrderRequest request, ServerCallContext context)
    {
        Console.WriteLine("Checking stock, processing payment...");

        return Task.FromResult(new OrderResponse { OrderId = Guid.NewGuid().ToString() });
    }
   
}
