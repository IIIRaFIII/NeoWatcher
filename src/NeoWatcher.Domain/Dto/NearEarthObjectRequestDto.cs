using System;

namespace NeoWatcher.Domain.Dto
{
    public class NearEarthObjectRequestDto
    {
        public string Id { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public DateTime CloseApproachDate { get; set; }
        public double EstimatedDiameterMin { get; set; }
        public double EstimatedDiameterMax { get; set; }
        public bool IsPotentiallyHazardous { get; set; }
        public double RelativeVelocity { get; set; }
        public double MissDistanceKm { get; set; }
    }
}

