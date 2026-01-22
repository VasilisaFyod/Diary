using System;
using System.Collections.Generic;

namespace Kursovai.Model;

public partial class Medium
{
    public int MediaId { get; set; }

    public int? EntryId { get; set; }
    public byte[] ImageData { get; set; }

    public string Type { get; set; } = null!;

    public string Url { get; set; } = null!;

    public DateTime CreatedAt { get; set; }

    public virtual Entry? Entry { get; set; }
}
