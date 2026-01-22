using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.IO;
using System.Windows.Documents;
using System.Windows;
using System.Text;
using System.Diagnostics;

namespace Kursovai.Model;

public partial class Entry
{
    public int EntryId { get; set; }

    public int? EmotionId { get; set; }

    public int? UserId { get; set; }

    public string Content { get; set; } = null!;

    public DateTime CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public virtual Emotion? Emotion { get; set; }

    public virtual ICollection<Medium> Media { get; set; } = new List<Medium>();

    public virtual User? User { get; set; }
   
    [NotMapped]
    public string DecryptedContent
    {
        get => Content != null ? EncryptionHelper.Decrypt(Content) : null;
        set => Content = value != null ? EncryptionHelper.Encrypt(value) : null;
    }
    [NotMapped]
    public FlowDocument FormattedContent
    {
        get
        {
            var doc = new FlowDocument();
            if (!string.IsNullOrEmpty(Content))
            {
                try
                {
                    string decrypted = DecryptedContent;
                    if (decrypted.TrimStart().StartsWith("<"))
                    {
                        using (var stream = new MemoryStream(Encoding.UTF8.GetBytes(decrypted)))
                        {
                            var range = new TextRange(doc.ContentStart, doc.ContentEnd);
                            range.Load(stream, DataFormats.Xaml);
                            return doc;
                        }
                    }
                }
                catch (Exception ex)
                {
                    Debug.WriteLine($"Ошибка загрузки XAML: {ex.Message}");
                }
                new TextRange(doc.ContentStart, doc.ContentEnd).Text = DecryptedContent;
            }
            return doc;
        }
        set
        {
            try
            {
                using (var stream = new MemoryStream())
                {
                    var range = new TextRange(value.ContentStart, value.ContentEnd);
                    range.Save(stream, DataFormats.Xaml);
                    DecryptedContent = Encoding.UTF8.GetString(stream.ToArray());
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка сохранения форматирования: {ex.Message}");
            }
        }
    }
}
