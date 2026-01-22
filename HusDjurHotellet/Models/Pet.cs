using System.ComponentModel.DataAnnotations;

namespace HusDjurHotellet.Models
{
    public class Pet
    {
        public int Id;
        [Required, MaxLength(30)]
        public string Name = string.Empty;
        [Required, MaxLength(50)]
        public string Type = string.Empty;
        [Required]
        public DateTime CheckInDate;
        [Required]
        public bool IsCheckedOut = true;
        public int OwnerId;
        public Owner? Owner { get; set; }
    }
}
