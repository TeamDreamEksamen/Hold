namespace HoldMicroservice.MessageProducer;

public interface IRabbitMQProducer
{
    Task PublishAsync<T>(T message, string exchange, string routingKey);
}