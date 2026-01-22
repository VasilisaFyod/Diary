using System;
using System.Collections.Generic;

namespace Kursovai.Model;

public partial class Emotion
{
    public int EmotionId { get; set; }

    public string Name { get; set; } = null!;
    public string ImagePath { get; set; }

    public virtual ICollection<Entry> Entries { get; set; } = new List<Entry>();
}
