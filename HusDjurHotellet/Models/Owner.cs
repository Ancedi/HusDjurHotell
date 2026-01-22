using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HusDjurHotellet.Models
{
    public class Owner
    {
        public int Id;
        [Required, MaxLength(100)]
        public string Name = string.Empty;
        public List<Pet> Pets { get; set; } = new();
    }
}
