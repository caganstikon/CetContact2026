namespace CetContact.Models;
using SQLite;

[Table("Contact")]
public class PhoneContact
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }
    [MaxLength(100)]
    public string? Name { get; set; }
    [MaxLength(100)]
    public string? PhoneNumber { get; set; }
    [MaxLength(200)]
    public string? Email { get; set; }

    [Ignore]
    public List<TelefonNo> Telefonlar { get; set; } = new List<TelefonNo>();

    [Ignore]
    public string TelefonlarText
    {
        get
        {
            if (Telefonlar == null || Telefonlar.Count == 0)
                return "Numara yok";

            List<string> numaralar = new List<string>();
            foreach (var t in Telefonlar)
                numaralar.Add(t.Numara);

            return string.Join(", ", numaralar);
        }
    }
}