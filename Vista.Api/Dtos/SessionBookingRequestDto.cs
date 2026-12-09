using System.ComponentModel.DataAnnotations;
namespace Vista.Api.Dtos
{
    public class SessionBookingRequestDto
    {
        [Range(1, int.MaxValue)]
        public int SessionId { get; set; }
        [Required]
        [DataType(DataType.Date)]
        public DateTime SessionDate { get; set; }
    }
}
