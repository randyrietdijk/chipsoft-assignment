using ChipSoftAssignment.API.Models;
using ChipSoftAssignment.API.Services;
using Microsoft.AspNetCore.Mvc;

namespace ChipSoftAssignment.API.Controllers
{
	[ApiController]
	[Route("/api/v1/[controller]")]
	public class DocumentsController : ControllerBase
	{
		private readonly IDocumentService _documentService;

		public DocumentsController(IDocumentService documentService)
		{
			_documentService = documentService;
		}
		
		[HttpGet]
		public IActionResult GetByReceiver([FromQuery] string receiver)
		{
			if (string.IsNullOrWhiteSpace(receiver))
				return BadRequest("Receiver is required.");

			List<DocumentVM> documents = _documentService.Get(receiver);
			return Ok(documents);
		}

		[HttpGet("{id:int}")]
		public IActionResult GetById([FromRoute] int id)
		{
			DocumentVM? document = _documentService.Get(id);

			if (document == null)
				return NotFound();

			return Ok(document);
		}

		[HttpPost]
		public IActionResult Create([FromBody] DocumentCreateForm request)
		{
			ValidatedResult<DocumentVM> result = _documentService.Create(request);
			if (!result.ValidationResult.IsValid)
			{
				return BadRequest(result.ValidationResult.Errors);
			}

			DocumentVM document = result.Result!;
			return CreatedAtAction(nameof(GetById), new { id = document.Id }, document);
		}
	}
}
