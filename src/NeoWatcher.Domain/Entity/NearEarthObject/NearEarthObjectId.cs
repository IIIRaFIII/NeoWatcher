using CSharpFunctionalExtensions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NeoWatcher.Domain.Entity.NearEarthObject
{
    public record NearEarthObjectId
    {
        public string Value { get; }

        private NearEarthObjectId(string value) => Value = value;

        public static Result<NearEarthObjectId> Create(string? input)
        {
            if (string.IsNullOrWhiteSpace(input))
                return Result.Failure<NearEarthObjectId>("NASA ID cannot be empty or whitespace");

            var trimmed = input.Trim();

            // Дополнительная валидация (NASA ID обычно 7–10 цифр, иногда с буквами)
            if (trimmed.Length < 5 || trimmed.Length > 20)
                return Result.Failure<NearEarthObjectId>("NASA ID length should be 5–20 characters");

            return Result.Success(new NearEarthObjectId(trimmed));
        }
    }
}