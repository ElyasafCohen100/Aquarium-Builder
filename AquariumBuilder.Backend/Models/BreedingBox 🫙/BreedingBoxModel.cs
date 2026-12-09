using AquariumBuilder.Backend.Enums.BreedingBox;

namespace AquariumBuilder.Backend.Models.BreedingBox
{
    public class BreedingBoxModel
    {
        public Guid Id { get; set; } 
        public Guid? FishId { get; set; }

        public BreedingBoxSizeEnum Size { get; set; }
        public BreedingBoxStatusEnum Status { get; set; }

        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
    }
}
