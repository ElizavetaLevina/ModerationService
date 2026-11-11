using Confluent.Kafka;

namespace ModerationService.Options
{
    /// <summary>
    /// Конфигурация Kafka
    /// </summary>
    public class KafkaOptions
    {
        /// <summary>
        /// Адреса брокеров Kafka
        /// </summary>
        public string BootstrapServers { get; set; } = string.Empty;

        /// <summary>
        /// Конфигурация продюсера
        /// </summary>
        public ProducerOptions Producer { get; set; } = new();

        /// <summary>
        /// Конфигурация консьюмера
        /// </summary>
        public ConsumerOptions Consumer { get; set; } = new();

        /// <summary>
        /// Конфигурация продюсера Kafka
        /// </summary>
        public class ProducerOptions : ProducerConfig;

        /// <summary>
        /// Конфигурация консьюмера Kafka
        /// </summary>
        public class ConsumerOptions : ConsumerConfig;
    }
}
