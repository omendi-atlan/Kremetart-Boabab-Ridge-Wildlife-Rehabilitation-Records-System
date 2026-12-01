using Kremetart_Ridge_WinForm_Project;

var cases = new (int Score, string Status, string Housing)[]
{
    (0, "Critical", "Intensive Care Unit"),
    (19, "Critical", "Intensive Care Unit"),
    (20, "Serious", "High-Dependency Ward"),
    (39, "Serious", "High-Dependency Ward"),
    (40, "Stable", "Recovery Ward"),
    (59, "Stable", "Recovery Ward"),
    (60, "Recovering", "Outdoor Enclosure"),
    (79, "Recovering", "Outdoor Enclosure"),
    (80, "Release-Ready", "Pre-Release Camp"),
    (100, "Release-Ready", "Pre-Release Camp")
};

foreach (var item in cases)
{
    var actual = ClassificationHelper.Classify(item.Score);
    if (actual.Status != item.Status || actual.HousingUnit != item.Housing)
        throw new Exception($"Classification mismatch at score {item.Score}.");
}

foreach (int invalid in new[] { -1, 101 })
{
    try
    {
        ClassificationHelper.Classify(invalid);
        throw new Exception($"Invalid score {invalid} was accepted.");
    }
    catch (ArgumentOutOfRangeException)
    {
        // Expected.
    }
}

Console.WriteLine($"PASS: {cases.Length} valid boundaries and 2 invalid inputs.");
