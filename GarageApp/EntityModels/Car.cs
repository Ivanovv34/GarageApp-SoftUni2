using GarageApp.EntityModels.Enums;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using static GarageApp.Common.EntityValidation;

namespace GarageApp.EntityModels
{
    public class Car
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(CarMakeMaxLength)]
        public string Make { get; set; } = null!;

        [Required]
        [MaxLength(CarMakeMaxLength)]
        public string Model { get; set; } = null;

        public int Year { get; set; }

        [Required]
        public CarChassisType CarChasisType { get; set; }

        public bool IsAvailable { get; set; } = false;

        //Foreign
        [Required]
        [ForeignKey(nameof(Garage))]
        public Guid GarageId { get; set; }

        public virtual Garage Garage { get; set; } = null!;






    }
}
