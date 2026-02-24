using FluentValidation.Results;

namespace ChipSoftAssignment.API.Models
{
	public class ValidatedResult<T>
		where T : class
	{
		public ValidationResult ValidationResult { get; set; } = new();
		public T? Result { get; set; }

		public ValidatedResult<T> WithValidation(ValidationResult validationResult)
		{
			ValidationResult = validationResult;
			return this;
		}

		public ValidatedResult<T> WithResult(T result)
		{
			Result = result;
			return this;
		}
	}
}
