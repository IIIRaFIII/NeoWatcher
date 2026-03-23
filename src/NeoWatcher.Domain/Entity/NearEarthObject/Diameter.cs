using CSharpFunctionalExtensions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NeoWatcher.Domain.Entity.NearEarthObject
{
    public record Diameter
    {
        //EFCore
        private Diameter() { }
        public double MinMeters { get; }
        public double MaxMeters { get; }

        private Diameter(double min, double max)
        {
            MinMeters = min;
            MaxMeters = max;
        }

        public static Result<Diameter> Create(double min, double max)
        {
            if (min < 0) return Result.Failure<Diameter>("Min diameter cannot be negative");
            if (max < min) return Result.Failure<Diameter>("Max diameter cannot be less than min");
            return Result.Success(new Diameter(min, max));
        }

        public double AverageMeters => (MinMeters + MaxMeters) / 2;
    }
}