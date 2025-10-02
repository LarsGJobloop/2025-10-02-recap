using Models;

namespace Services;

public class HumanMemoryService
{
  private List<HumanMemory> HumanMemories;

  public HumanMemoryService()
  {
    HumanMemories = new List<HumanMemory>();
  }

  public HumanMemory Memorize(HumanMemoryCreateInfo createInfo)
  {
    var newMemory = new HumanMemory(createInfo);
    HumanMemories.Add(newMemory);
    return newMemory;
  }

  public List<HumanMemory> RecallAllMemories()
  {
    return HumanMemories;
  }
}