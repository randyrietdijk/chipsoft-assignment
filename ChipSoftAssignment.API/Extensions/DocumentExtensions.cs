using ChipSoftAssignment.API.Models;

namespace ChipSoftAssignment.API.Extensions
{
	public static class DocumentExtensions
	{
		public static DocumentVM ToVm(this Document document)
		{
			return new DocumentVM
			{
				Id = document.Id,
				Sender = document.Sender,
				Receiver = document.Receiver,
				Type = document.Type,
				Content = document.Content,
				CreatedOnUtc = document.CreatedOnUtc
			};
		}
	}
}
