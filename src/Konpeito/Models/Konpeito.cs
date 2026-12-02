using Konpeito.Enums;

namespace Konpeito.Models;

public class Konpeito
{
  public string Name { get; set;}                     # Every spirit should have a name!
  public Personality Personality { get; set; }        # Their long-term identity
  public Disposition Disposition { get; set; }        # Their current mood
  public int Age { get; set; }                        # Their age in terms of life stage
  public DateTime BirthDate { get; set; }             # How long they've existed
  public DateTime LastObservedActivity { get; set; }  # The last time it saw something
  
  public Konpeito(string name)
  {
    Name = name;
    Personality = Personality.Curious;
    Disposition = Disposition.Curious;
    Age = 0;
    BirthDate = DateTime.Now;
    LastObservedActivity = DateTime.Now;
  }
}