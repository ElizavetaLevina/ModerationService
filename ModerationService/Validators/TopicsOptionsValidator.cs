using Microsoft.Extensions.Options;
using ModerationService.Options;


namespace ModerationService.Validators
{
    public class TopicsOptionsValidator : IValidateOptions<TopicsOptions>
    {
        public ValidateOptionsResult Validate(string? name, TopicsOptions options)
        {
            var errors = new List<string>();

            if (string.IsNullOrWhiteSpace(options.CommentsToModerate))
                errors.Add("Topics:CommentsToModerate не заполнен");

            if (string.IsNullOrWhiteSpace(options.ModerationResults))
                errors.Add("Topics:ModerationResults не заполнен");

            return errors.Count == 0 ? ValidateOptionsResult.Success : ValidateOptionsResult.Fail(errors);
        }
    }
}
