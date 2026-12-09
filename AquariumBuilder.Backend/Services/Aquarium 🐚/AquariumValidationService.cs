using AquariumBuilder.Backend.Models.Fish;
using AquariumBuilder.Backend.Enums.Aquarium;
using AquariumBuilder.Backend.Services.Interfaces.Aquarium;


namespace AquariumBuilder.Backend.Services.Aquarium
{
    public class AquariumValidationService : IAquariumValidationService
    {
        public bool HasBiologicalMedia(int fishCount, bool hasBiologicalMedia)
        {
            if (fishCount > 0 && !hasBiologicalMedia)
            {
                return false;
            }
            return true;
        }

        public bool IsDecorationsValidForFish(int minDecorationsRequired, int decorationsCount)
        {
            return decorationsCount >= minDecorationsRequired;
        }

        public bool IsSchoolingFishCountValid(bool isSchoolFish, int currentCountSchoolFish, int minSchoolSize)
        {
            if (!isSchoolFish)
            {
                return true;
            }
            return currentCountSchoolFish >= minSchoolSize;

        }

        public bool IsFishWaterTypeCompatible(AquariumWaterTypeEnum aquariumWaterType, AquariumWaterTypeEnum fishRequiredWaterType)
        {
            return aquariumWaterType == fishRequiredWaterType;
        }
    }
}
    