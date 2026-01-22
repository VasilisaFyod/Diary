namespace Kursovai.Model
{
    public class DiaryEntry
    {
        public int EntryId { get; set; }
        public DateTime CreatedTime { get; set; }
        public string PreviewText { get; set; }
        public string? EmotionImagePath { get; set; }
        public Entry FullEntry { get; set; }
    }
}
