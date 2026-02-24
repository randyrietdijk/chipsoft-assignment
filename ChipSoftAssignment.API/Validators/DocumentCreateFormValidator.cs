using ChipSoftAssignment.API.Models;
using FluentValidation;

namespace ChipSoftAssignment.API.Validators
{
	public class DocumentCreateFormValidator : AbstractValidator<DocumentCreateForm>
	{
		public DocumentCreateFormValidator()
		{
			RuleFor(x => x.Sender)
				.NotEmpty()
				.MaximumLength(100);

			RuleFor(x => x.Receiver)
				.NotEmpty()
				.MaximumLength(100)
				.NotEqual(x => x.Sender).WithMessage("The sender and receiver cannot be the same.");

			RuleFor(x => x.Content)
				.NotEmpty()
				.MaximumLength(5000);

			RuleFor(x => x.Type)
				.IsInEnum();
		}
	}
}