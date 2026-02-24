using ChipSoftAssignment.API.Enums;
using ChipSoftAssignment.API.Models;
using ChipSoftAssignment.API.Repositories;
using ChipSoftAssignment.API.Services;
using FluentValidation;
using FluentValidation.Results;
using Microsoft.Extensions.Logging;
using Moq;

namespace ChipSoftAssignment.Tests
{
	public class DocumentServiceTests
	{
		private readonly Mock<IValidator<DocumentCreateForm>> _validatorMock;
		private readonly Mock<ILogger<DocumentService>> _loggerMock;

		private readonly DocumentService _service;

		public DocumentServiceTests()
		{
			_validatorMock = new Mock<IValidator<DocumentCreateForm>>();
			_loggerMock = new Mock<ILogger<DocumentService>>();

			var repository = new InMemoryDocumentRepository();
			_service = new DocumentService(repository, _validatorMock.Object, _loggerMock.Object);
		}

		[Fact]
		public void GetById_ReturnsNull_WhenDocumentDoesNotExist()
		{
			DocumentVM? result = _service.Get(1);

			Assert.Null(result);

			_loggerMock.Verify(
				x => x.Log(It.IsAny<LogLevel>(), It.IsAny<EventId>(), It.IsAny<It.IsAnyType>(), It.IsAny<Exception>(), It.IsAny<Func<It.IsAnyType, Exception?, string>>()),
				Times.Never
			);
		}

		[Fact]
		public void ValidModel_AddsDocument_AndReturnsResult()
		{
			var model = new DocumentCreateForm
			{
				Sender = "Ziekenhuis A",
				Receiver = "Verpleeghuis B",
				Type = DocumentType.MedicationInformation,
				Content = "..."
			};

			_validatorMock
				.Setup(x => x.Validate(model))
				.Returns(new ValidationResult());

			ValidatedResult<DocumentVM> result = _service.Create(model);

			Assert.True(result.ValidationResult.IsValid);
			Assert.NotNull(result.Result);
			Assert.Equal("Ziekenhuis A", result.Result.Sender);
			Assert.Equal("Verpleeghuis B", result.Result.Receiver);
			Assert.Equal(1, result.Result.Id);

			DocumentVM? stored = _service.Get(1);
			Assert.NotNull(stored);

			_loggerMock.Verify(
				x => x.Log(It.IsAny<LogLevel>(), It.IsAny<EventId>(), It.IsAny<It.IsAnyType>(), It.IsAny<Exception>(), It.IsAny<Func<It.IsAnyType, Exception?, string>>()),
				Times.Exactly(2 /* Create + Get */)
			);
		}

		[Fact]
		public void InvalidModel_ReturnsValidationErrors()
		{
			DocumentCreateForm model = new DocumentCreateForm()
			{
				Sender = "A",
				Receiver = "",
				Type = DocumentType.AllergyInformation,
				Content = "..."
			};

			var failures = new List<ValidationFailure>
			{
				new("Receiver", "Receiver is required")
			};

			_validatorMock
				.Setup(x => x.Validate(model))
				.Returns(new ValidationResult(failures));

			ValidatedResult<DocumentVM> result = _service.Create(model);

			Assert.False(result.ValidationResult.IsValid);
			Assert.Null(result.Result);

			DocumentVM? stored = _service.Get(1);
			Assert.Null(stored);

			_loggerMock.Verify(
				x => x.Log(It.IsAny<LogLevel>(), It.IsAny<EventId>(), It.IsAny<It.IsAnyType>(), It.IsAny<Exception>(), It.IsAny<Func<It.IsAnyType, Exception?, string>>()),
				Times.Never
			);
		}

		[Fact]
		public void GetByReceiver_ReturnsMatchingDocuments()
		{
			var model = new DocumentCreateForm
			{
				Sender = "Ziekenhuis A",
				Receiver = "Verpleeghuis B",
				Type = DocumentType.ReferralLetter,
				Content = "..."
			};

			_validatorMock
				.Setup(x => x.Validate(It.IsAny<DocumentCreateForm>()))
				.Returns(new ValidationResult());

			_service.Create(model);
			_service.Create(model);

			List<DocumentVM> result = _service.Get("Verpleeghuis B");

			Assert.Equal(2, result.Count);
			Assert.All(result, x => Assert.Equal("Verpleeghuis B", x.Receiver));

			_loggerMock.Verify(
				x => x.Log(It.IsAny<LogLevel>(), It.IsAny<EventId>(), It.IsAny<It.IsAnyType>(), It.IsAny<Exception>(), It.IsAny<Func<It.IsAnyType, Exception?, string>>()),
				Times.Exactly(3 /* Create + Create + Get */)
			);
		}
	}
}
