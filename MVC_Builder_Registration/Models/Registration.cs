using System.ComponentModel.DataAnnotations;

namespace MVC_Builder_Registration.Models
{
    public class Registration
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string EventName { get; set; }

        [Required]
        [DataType(DataType.Date)]
        public DateTime EventDate { get; set; }

        [Required]
        public string AttendeeName { get; set; }

        [Required]
        public string AttendeeEmail { get; set; }

        [Required]
        [Range(0, 10000)]
        public double EventFee { get; set; }
    }
}
