using ChipSoftAssignment.API.Enums;
using ChipSoftAssignment.API.Models;
using ChipSoftAssignment.API.Validators;
using FluentValidation.TestHelper;

namespace ChipSoftAssignment.Tests
{
	public class DocumentCreateFormValidatorTests
	{
		private readonly DocumentCreateFormValidator _validator = new();

		[Fact]
		public void Should_Have_Error_When_Sender_Is_Empty()
		{
			var model = new DocumentCreateForm
			{
				Sender = "",
				Receiver = "Verpleeghuis B",
				Content = "...",
				Type = DocumentType.ReferralLetter
			};

			TestValidationResult<DocumentCreateForm> result = _validator.TestValidate(model);

			result.ShouldHaveValidationErrorFor(x => x.Sender);
		}

		[Fact]
		public void Should_Have_Error_When_Sender_And_Receiver_Are_Same()
		{
			var model = new DocumentCreateForm
			{
				Sender = "Ziekenhuis A",
				Receiver = "Ziekenhuis A",
				Content = "...",
				Type = DocumentType.AllergyInformation
			};

			TestValidationResult<DocumentCreateForm> result = _validator.TestValidate(model);

			result.ShouldHaveValidationErrorFor(x => x.Receiver)
				  .WithErrorMessage("The sender and receiver cannot be the same.");
		}

		[Fact]
		public void Should_Not_Have_Error_When_Model_Is_Valid()
		{
			var model = new DocumentCreateForm
			{
				Sender = "Ziekenhuis A",
				Receiver = "Verpleeghuis B",
				Content = "...",
				Type = DocumentType.MedicationInformation
			};

			TestValidationResult<DocumentCreateForm> result = _validator.TestValidate(model);

			result.ShouldNotHaveAnyValidationErrors();
		}
	}
}