using ChipSoftAssignment.API.Models;
using System.Collections.Concurrent;

namespace ChipSoftAssignment.API.Repositories
{
	public class InMemoryDocumentRepository : IDocumentRepository
	{
		private readonly ConcurrentDictionary<int, Document> _storage = new();
		private int _currentId = 0;

		public Document? Get(int id)
		{
			_storage.TryGetValue(id, out Document? document);
			return document;
		}

		public List<Document> GetByReceiver(string receiver)
		{
			List<Document> documents = [.. _storage.Values.Where(x => string.Equals(x.Receiver, receiver, StringComparison.OrdinalIgnoreCase))];
			return documents;
		}

		public Document Add(Document document)
		{
			int id = Interlocked.Increment(ref _currentId);
			document.Id = id;

			_storage[id] = document;
			return document;
		}
	}
}