using ModerationService.BLL.Interfaces;

namespace ModerationService.BLL.Logics
{
	public class PostProcessedMessageLogic(IPostProcessedMessageRepository messageRepository) : IPostProcessedMessageLogic
	{
		private readonly IPostProcessedMessageRepository _messageRepository = messageRepository;
        
		public Task<int> AddMessage(Guid messageId, CancellationToken token = default)
		{
			return _messageRepository.AddMessage(messageId, token);
		}

		public Task<bool> HasMessage(Guid messageId, CancellationToken token = default)
		{
			return _messageRepository.HasMessage(messageId, token);
		}

		public Task DeleteMessages(DateTime deleteBefore, CancellationToken token = default)
		{
			return _messageRepository.DeleteMessages(deleteBefore, token);
		}
	}
}