using ChipSoftAssignment.API.Models;

namespace ChipSoftAssignment.API.Repositories
{
	public interface IDocumentRepository
	{
		Document? Get(int id);
		List<Document> GetByReceiver(string receiver);
		Document Add(Document document);
	}
}
