using ModerationService.BLL.Interfaces;

namespace ModerationService.BLL.Logics
{
	public class PostProcessedMessageLogic(IPostProcessedMessageRepository messageRepository) : IPostProcessedMessageLogic
	{
		private readonly IPostProcessedMessageRepository _messageRepository = messageRepository;
        
		public async Task AddMessage(Guid messageId, CancellationToken token = default)
		{
			await _messageRepository.AddMessage(messageId, token);
		}

		public async Task<bool> HasMessage(Guid messageId, CancellationToken token = default)
		{
			return await _messageRepository.HasMessage(messageId, token);
		}

		public async Task DeleteMessages(DateTime deleteBefore, CancellationToken token = default)
		{
			await _messageRepository.DeleteMessages(deleteBefore, token);
		}
	}
}