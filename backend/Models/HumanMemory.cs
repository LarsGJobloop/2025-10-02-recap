namespace Models;

public class HumanMemory
{
  public Guid Id { get; init; }
  public string Description { get; init; }
  public DateTime CreatedAt { get; init; }

  public HumanMemory(HumanMemoryCreateInfo createInfo)
  {
    Id = Guid.NewGuid();
    Description = createInfo.Description;
    CreatedAt = DateTime.Now;
  }
}

public class HumanMemoryCreateInfo
{
  public required string Description { get; set; }
}