using Microsoft.Extensions.Options;
using ModerationService.BLL.Interfaces;
using ModerationService.Options;

namespace ModerationService.HostedServices
{
	public class CommentModerationResultsPublisherService(
		IServiceProvider serviceProvider,
		IOptions<CommentModerationResultsPublisherOptions> optionsPublisher,
        IOptions<TopicsOptions> optionsTopics,
        ILogger<CommentModerationResultsPublisherService> logger
		) : BackgroundService
	{
        private readonly IServiceProvider _serviceProvider = serviceProvider;
		private readonly IOptions<CommentModerationResultsPublisherOptions> _optionsPublisher = optionsPublisher;
		private readonly IOptions<TopicsOptions> _optionsTopics = optionsTopics;
		private readonly ILogger<CommentModerationResultsPublisherService> _logger = logger;
        
		protected override async Task ExecuteAsync(CancellationToken token)
		{
			while (!token.IsCancellationRequested)
			{
				try
				{
					using var scope = _serviceProvider.CreateScope();
					var logic = scope.ServiceProvider.GetRequiredService<ICommentModerationResultsPublisherLogic>();
					var count = await logic.PublishCommentModerationResults(_optionsTopics.Value.ModerationResults, token);

					if (count == 0)
						await Task.Delay(TimeSpan.FromSeconds(_optionsPublisher.Value.DelaySeconds), token);
					else
                    	_logger.LogInformation("Опубликовано {Count} комментариев", count);
						
				}
				catch (OperationCanceledException) when (token.IsCancellationRequested)
				{
					break;
				}
				catch (Exception ex)
				{
					_logger.LogError(ex, "Ошибка в фоновом процессе публикации");
					await Task.Delay(TimeSpan.FromSeconds(_optionsPublisher.Value.DelaySeconds));
				}
			}
		}
	}
}