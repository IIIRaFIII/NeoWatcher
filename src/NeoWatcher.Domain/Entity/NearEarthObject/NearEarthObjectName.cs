using CSharpFunctionalExtensions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NeoWatcher.Domain.Entity.NearEarthObject
{
    public class NearEarthObjectName
    {
        public string Value { get; }

        private NearEarthObjectName(string value) => Value = value;

        public static Result<NearEarthObjectName> Create(string? input)
        {
            if (string.IsNullOrWhiteSpace(input))
                return Result.Failure<NearEarthObjectName>("Name cannot be empty");

            var trimmed = input.Trim();
            if (trimmed.Length < 3 || trimmed.Length > 100)
                return Result.Failure<NearEarthObjectName>("Name length should be 3–100 characters");

            return Result.Success(new NearEarthObjectName(trimmed));
        }
    }
}