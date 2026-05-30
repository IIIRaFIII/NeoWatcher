using System.Text.Json.Serialization;
using CSharpFunctionalExtensions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NeoWatcher.Domain.Entity.NearEarthObject
{
    public class NearEarthObject
    {
        //EFCore
        private NearEarthObject() { }

        public NearEarthObjectId Id { get; private set; }
        public NearEarthObjectName Name { get; private set; }
        public DateTime CloseApproachDate { get; private set; }
        public Diameter EstimatedDiameter { get; private set; }
        public bool IsPotentiallyHazardous { get; private set; } // потенциально опасен
        public VelocityKmH RelativeVelocity { get; private set; } // Относительная скорость сближения с Землёй
        public double MissDistanceKm { get; private set; } //Минимальное расстояние пролёта от Земли в километрах
        public DateTime CreatedAt { get; private set; }
        public DateTime? UpdatedAt { get; private set; }

        [JsonConstructor]
        private NearEarthObject(
            NearEarthObjectId id,
            NearEarthObjectName name,
            DateTime closeApproachDate,
            Diameter estimatedDiameter,
            bool isPotentiallyHazardous,
            VelocityKmH relativeVelocity,
            double missDistanceKm)
        {
            Id = id;
            Name = name;
            CloseApproachDate = closeApproachDate;
            EstimatedDiameter = estimatedDiameter;
            IsPotentiallyHazardous = isPotentiallyHazardous;
            RelativeVelocity = relativeVelocity;
            MissDistanceKm = missDistanceKm;
            CreatedAt = DateTime.UtcNow;
            UpdatedAt = null;
        }

        public static Result<NearEarthObject> Create(
        NearEarthObjectId id,
        NearEarthObjectName name,
        DateTime closeApproachDate,
        Diameter estimatedDiameter,
        bool isPotentiallyHazardous,
        VelocityKmH relativeVelocity,
        double missDistanceKm)
        {
            // Минимальные проверки (то, что нельзя проверить в самих Value Object'ах)
            if (missDistanceKm < 0)
                return Result.Failure<NearEarthObject>("Miss distance cannot be negative");

            return Result.Success(new NearEarthObject(
                id,
                name,
                closeApproachDate,
                estimatedDiameter,
                isPotentiallyHazardous,
                relativeVelocity,
                missDistanceKm));
        }
    }
}