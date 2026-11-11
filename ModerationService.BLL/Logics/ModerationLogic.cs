using BogaNet.BWF;
using ModerationService.BLL.Interfaces;

namespace ModerationService.BLL.Logics
{
	public class ModerationLogic : IModerationLogic
	{
		public bool IsPostApproved(string title, string textPost)
		{
			var fullText = $"{title} {textPost}";
			return !Pacifier.Instance.Contains(fullText);
		}

		public bool IsCommentApproved(string content)
		{
            return !Pacifier.Instance.Contains(content);
		}
	}
}
