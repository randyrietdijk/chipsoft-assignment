using ChipSoftAssignment.API.Enums;

namespace ChipSoftAssignment.API.Models
{
	public class DocumentCreateForm
	{
		public required string Sender { get; set; }
		public required string Receiver { get; set; }
		public DocumentType Type { get; set; }
		public required string Content { get; set; }
	}
}
