using Confluent.Kafka;
using Microsoft.Extensions.Options;
using ModerationService.Options;


namespace ModerationService.Validators

{
    public class KafkaOptionsValidator : IValidateOptions<KafkaOptions>
    {
        public ValidateOptionsResult Validate(string? name, KafkaOptions options)
        {
            var errors = new List<string>();

            if (string.IsNullOrWhiteSpace(options.BootstrapServers))
                errors.Add("Kafka:BootstrapServers не заполнен");

            if (string.IsNullOrWhiteSpace(options.Producer.ClientId))
                errors.Add("Kafka:Producer:ClientId не заполнен");

            if (string.IsNullOrWhiteSpace(options.Consumer.ClientId))
                errors.Add("Kafka:Consumer:ClientId не заполнен");

            if (string.IsNullOrWhiteSpace(options.Consumer.GroupId))
                errors.Add("Kafka:Consumer:GroupId не заполнен");

            if (options.Producer.LingerMs is < 0 or > 1000)
                errors.Add("Kafka:Producer:LingerMs должен быть от 0 до 1000");

            if (options.Producer.MessageTimeoutMs <= 0)
                errors.Add("Kafka:Producer:MessageTimeoutMs должен быть больше 0");

            if (options.Consumer.MaxPollIntervalMs < options.Consumer.SessionTimeoutMs)
                errors.Add("Kafka:Consumer:MaxPollIntervalMs должен быть >= SessionTimeoutMs");

            if (options.Producer.Acks == Acks.None)
                errors.Add("Kafka:Producer:Acks=None недопустим (возможна потеря сообщений)");

            return errors.Count == 0 ? ValidateOptionsResult.Success : ValidateOptionsResult.Fail(errors);
        }
    }
}
