using ChipSoftAssignment.API.Enums;

namespace ChipSoftAssignment.API.Models
{
	public class Document
	{
		public int Id { get; set; }
		public required string Sender { get; set; }
		public required string Receiver { get; set; }
		public DocumentType Type { get; set; }
		public required string Content { get; set; }
		public DateTime CreatedOnUtc { get; set; }
	}
}
