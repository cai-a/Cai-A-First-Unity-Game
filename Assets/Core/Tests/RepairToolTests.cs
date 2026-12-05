using NUnit.Framework;

public class RepairToolTests
{
    [Test]
    public void SuccessfulRepairConsumesOneUse()
    {
        Crate testCrate = new Crate();
        testCrate.TakeDamage(4);
        RepairTool repairTool = new RepairTool(2);

        bool isSuccessful = repairTool.Use(testCrate);
        
        Assert.That(isSuccessful, Is.True);
        Assert.That(repairTool.UsesRemaining, Is.EqualTo(1));
        Assert.That(testCrate.Durability, Is.EqualTo(3));
    }

    [Test]
    public void UsingToolOnFullCratePreservesUses()
    {
        Crate testCrate = new Crate();
        RepairTool repairTool = new RepairTool(2);

        bool isSuccessful = repairTool.Use(testCrate);
        
        Assert.That(isSuccessful, Is.False);
        Assert.That(repairTool.UsesRemaining, Is.EqualTo(2));
        Assert.That(testCrate.Durability, Is.EqualTo(5));
    }



}