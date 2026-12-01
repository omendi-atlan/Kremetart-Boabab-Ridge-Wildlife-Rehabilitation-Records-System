using System;
using System.Collections.Generic;
using System.Globalization;

namespace Kremetart_Ridge_WinForm_Project
{
    public static class AnimalIdGenerator
    {
        public static string GetNextId(IEnumerable<Animal> animals)
        {
            if (animals == null)
                throw new ArgumentNullException(nameof(animals));

            int highestId = 0;
            foreach (Animal animal in animals)
            {
                if (animal == null || !animal.AnimalId.StartsWith("WR-", StringComparison.OrdinalIgnoreCase))
                    continue;

                int currentId;
                if (int.TryParse(animal.AnimalId.Substring(3), NumberStyles.None,
                    CultureInfo.InvariantCulture, out currentId))
                    highestId = Math.Max(highestId, currentId);
            }

            if (highestId >= 9999)
                throw new InvalidOperationException("The animal ID range WR-0001 to WR-9999 has been exhausted.");

            return "WR-" + (highestId + 1).ToString("D4", CultureInfo.InvariantCulture);
        }
    }
}
