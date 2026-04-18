using System.ComponentModel.DataAnnotations;

namespace PlantCare.Models
{
    public class CareTip
    {
        [Key]
        public int TipId { set; get; }

        [Required]
        public string Condition { set; get; }

        [Required]
        public string Cause { set; get; }

        [Required]
        public string Solution { set; get; }

        [Required]
        public int PlantId { set; get; }
        public Plant Plant { set; get; }
    }
}
