using ChipSoftAssignment.API.Extensions;
using ChipSoftAssignment.API.Models;
using ChipSoftAssignment.API.Repositories;
using FluentValidation;
using FluentValidation.Results;

namespace ChipSoftAssignment.API.Services
{
	public class DocumentService : IDocumentService
	{
		private readonly IDocumentRepository _repository;
		private readonly IValidator<DocumentCreateForm> _documentCreateFormValidator;
		private readonly ILogger<DocumentService> _logger;

		public DocumentService(IDocumentRepository repository, IValidator<DocumentCreateForm> documentCreateFormValidator, ILogger<DocumentService> logger)
		{
			_repository = repository;
			_documentCreateFormValidator = documentCreateFormValidator;
			_logger = logger;
		}

		public DocumentVM? Get(int id)
		{
			Document? document = _repository.Get(id);

			if (document != null)
			{
				_logger.LogInformation("Document {DocumentId} retrieved", id);
			}

			return document?.ToVm();
		}

		public List<DocumentVM> Get(string receiver)
		{
			List<Document> documents = _repository.GetByReceiver(receiver);

			_logger.LogInformation("All documents retrieved for receiver {Receiver}", receiver);

			return [.. documents.Select(x => x.ToVm())];
		}

		public ValidatedResult<DocumentVM> Create(DocumentCreateForm model)
		{
			var validatedResult = new ValidatedResult<DocumentVM>();

			ValidationResult validationResult = _documentCreateFormValidator.Validate(model);
			if (!validationResult.IsValid)
			{
				return validatedResult.WithValidation(validationResult);
			}

			var document = new Document
			{
				Sender = model.Sender,
				Receiver = model.Receiver,
				Type = model.Type,
				Content = model.Content,
				CreatedOnUtc = DateTime.UtcNow
			};

			Document stored = _repository.Add(document);

			// Content is not logged due to sensitivity of medical data
			_logger.LogInformation("Document {DocumentId} exchanged from {Sender} to {Receiver} of type {Type}", stored.Id, stored.Sender, stored.Receiver, stored.Type);

			return validatedResult.WithResult(stored.ToVm());
		}
	}
}
