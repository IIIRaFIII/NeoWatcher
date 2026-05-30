using CSharpFunctionalExtensions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NeoWatcher.Domain.Entity.NearEarthObject
{
    public record VelocityKmH
    {
        public double Value { get; }
        private VelocityKmH(double value) => Value = value;
        public static Result<VelocityKmH> Create(double kmPerHour)
        {
            if (kmPerHour <= 0) return Result.Failure<VelocityKmH>("Velocity must be positive");
            return Result.Success(new VelocityKmH(kmPerHour));
        }
    }
}