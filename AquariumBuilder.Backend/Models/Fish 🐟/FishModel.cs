using AquariumBuilder.Backend.Enums;
using AquariumBuilder.Backend.Enums.Fish;
using AquariumBuilder.Backend.Enums.Aquarium;


namespace AquariumBuilder.Backend.Models.Fish
{
    public class FishModel
    {
        public Guid Id { get; set; }

        public string Name { get; set; } = string.Empty;
        public string Species { get; set; } = string.Empty; // Guppy,Tetra, etc.. 

        public bool IsAlive { get; set; }
        public int AgeInDays { get; set; }
        public int MinDecorationsRequired { get; set; }

        public bool IsSchoolingFish { get; set; }
        public int MinSchoolSize{ get; set; }

        public FishHealthStatusEnum HealthStatus { get; set; }
        public AquariumWaterTypeEnum RequiredWaterType { get; set; }    
        public FishReproductionTypeEnum ReproductionType { get; set; }
    }
}
