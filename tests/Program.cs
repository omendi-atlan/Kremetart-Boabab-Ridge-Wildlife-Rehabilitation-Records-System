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

Assert(AnimalIdGenerator.GetNextId(new List<Animal>()) == "WR-0001", "First animal ID was not generated.");
var existingAnimals = new List<Animal>
{
    new Animal("WR-0001", "Lion", "Panthera leo", 4, 25),
    new Animal("WR-0004", "Zebra", "Equus quagga", 3, 60),
    new Animal("legacy", "Unknown", "Unknown", 1, 50)
};
Assert(AnimalIdGenerator.GetNextId(existingAnimals) == "WR-0005", "Next animal ID was not generated correctly.");
AssertThrows<InvalidOperationException>(
    () => AnimalIdGenerator.GetNextId(new List<Animal> { new Animal("WR-9999", "Lion", "Panthera leo", 4, 90) }),
    "Exhausted animal ID range was not rejected.");

static void Assert(bool condition, string message)
{
    if (!condition) throw new InvalidOperationException(message);
}

static void AssertThrows<TException>(Action action, string message) where TException : Exception
{
    try { action(); }
    catch (TException) { return; }
    throw new InvalidOperationException(message);
}

Console.WriteLine($"PASS: {cases.Length} classification boundaries, 2 invalid scores and animal ID generation.");
