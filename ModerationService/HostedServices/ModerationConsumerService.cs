using Confluent.Kafka;
using Microsoft.Extensions.Options;
using ModerationService.BLL.Interfaces;
using ModerationService.Options;
using System.Text.Json;

namespace ModerationService.HostedServices
{
    public class ModerationConsumerService(
        IServiceProvider serviceProvider,
        IConsumer<string, string> consumer,
        IOptions<TopicsOptions> optionsTopics,
        IOptions<CommentModerationConsumerOptions> optionsConsumer,
        ILogger<ModerationConsumerService> logger
    ) : BackgroundService
    {
        private readonly IServiceProvider _serviceProvider = serviceProvider;
        private readonly IConsumer<string, string> _consumer = consumer;
        private readonly IOptions<TopicsOptions> _optionsTopics = optionsTopics;
        private readonly IOptions<CommentModerationConsumerOptions> _optionsConsumer = optionsConsumer;
        private readonly ILogger<ModerationConsumerService> _logger = logger;

        protected override async Task ExecuteAsync(CancellationToken token)
        {
            _consumer.Subscribe(_optionsTopics.Value.CommentsToModerate);
            await Task.Yield();

            try
            {
	            while (!token.IsCancellationRequested)
	            {
		            ConsumeResult<string, string>? consumeResult = null;
		            try
		            {
			            consumeResult = _consumer.Consume(token);

			            if (consumeResult != null)
			            {
				            using var scope = _serviceProvider.CreateScope();
				            var logic = scope.ServiceProvider.GetRequiredService<ICommentModerationConsumerLogic>();
				            await logic.CommentModerate(consumeResult, token);

				            _consumer.Commit(consumeResult);
			            }

		            }
		            catch (OperationCanceledException) when (token.IsCancellationRequested)
		            {
			            break;
		            }
					catch (JsonException ex)
					{
						_logger.LogError(ex, "Ошибка дессериализации, сообщение пропускается");
						_consumer.Commit();
					}
		            catch (Exception ex)
		            {
			            var messageId = consumeResult?.Message?.Key ?? "unknown";
			            _logger.LogError(ex, "Ошибка при обработке сообщения {MessageKey}", messageId);
			            await Task.Delay(TimeSpan.FromSeconds(_optionsConsumer.Value.DelaySeconds));
		            }
	            }
            }
            finally
            {
	            _consumer.Close();
            }
        }
    }
}