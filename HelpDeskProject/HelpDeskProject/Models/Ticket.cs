using System.ComponentModel.DataAnnotations;

namespace HelpDeskProject.Models
{
    public class Ticket
    {
        public int Id { get; set; } //Llave primaria

        [Required(ErrorMessage = "The title is required.")]
        [StringLength(100, ErrorMessage = "The title cannot exceed 100 characters.")]
        public string Title { get; set; } = string.Empty;

        [Required(ErrorMessage = "The description is required.")]
        public string Description { get; set; } = string.Empty;

        //DateTime when the ticket was created
        public DateTime CreationDate { get; set; } = DateTime.Now;

        public string State { get; set; } = "Open";

        public string Priority { get; set; } = "Low";

        public string? UserId { get; set; }
    }
}
