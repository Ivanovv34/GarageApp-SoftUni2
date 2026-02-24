using System.ComponentModel.DataAnnotations;

using static GarageApp.Common.EntityValidation;

namespace GarageApp.EntityModels
{
    public class Garage
    {
        [Key]
        public Guid Id { get; set; }

        [Required]
        [MaxLength(GarageMaxName)]
        public string Name { get; set; }

        [Required]
        [MaxLength(GarageLocationMaxLength)]
        public string Location { get; set; }

        public ICollection<Car> Cars { get; set; }
          = new HashSet<Car>();
    }
}
