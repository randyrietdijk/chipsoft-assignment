using ChipSoftAssignment.API.Models;

namespace ChipSoftAssignment.API.Services
{
	public interface IDocumentService
	{
		DocumentVM? Get(int id);
		List<DocumentVM> Get(string receiver);

		ValidatedResult<DocumentVM> Create(DocumentCreateForm model);
	}
}