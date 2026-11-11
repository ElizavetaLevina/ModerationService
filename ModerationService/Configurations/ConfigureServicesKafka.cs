using Confluent.Kafka;
using Microsoft.Extensions.Options;
using ModerationService.Options;
using ModerationService.Validators;

namespace ModerationService.Configurations
{
    /// <summary>
    /// Конфигурация Kafka
    /// </summary>
    public static class ConfigureServicesKafka
    {
        /// <summary>
        /// Регистрирует options, валидатор, клиентов Kafka
        /// </summary>
        /// <param name="services">Коллекция сервисов</param>
        /// <param name="configuration">Конфигурация приложения</param>
        public static void ConfigureServices(IServiceCollection services, IConfiguration configuration)
        {
            services.AddSingleton<IValidateOptions<KafkaOptions>, KafkaOptionsValidator>();
            services.AddSingleton<IValidateOptions<TopicsOptions>, TopicsOptionsValidator>();

            services.AddOptions<KafkaOptions>().Bind(configuration.GetSection("Kafka")).ValidateOnStart();

            services.AddOptions<TopicsOptions>().Bind(configuration.GetSection("Topics")).ValidateOnStart();

            services.AddSingleton<IProducer<string, string>>(sp =>
            {
                var options = sp.GetRequiredService<IOptions<KafkaOptions>>().Value;
                options.Producer.BootstrapServers = options.BootstrapServers;

                return new ProducerBuilder<string, string>(options.Producer)
                    .SetKeySerializer(Serializers.Utf8)
                    .SetValueSerializer(Serializers.Utf8)
                    .Build();
            });

            services.AddSingleton<IConsumer<string, string>>(sp =>
            {
                var options = sp.GetRequiredService<IOptions<KafkaOptions>>().Value;
                options.Consumer.BootstrapServers = options.BootstrapServers;

                return new ConsumerBuilder<string, string>(options.Consumer)
                    .SetKeyDeserializer(Deserializers.Utf8)
                    .SetValueDeserializer(Deserializers.Utf8)
                    .Build();
            });
        }
    }
}
