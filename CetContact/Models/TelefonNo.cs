using SQLite;

namespace CetContact.Models;

[Table("TelefonNo")]
public class TelefonNo
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }

    [Indexed]
    public int ContactId { get; set; }

    [MaxLength(20)]
    public string Numara { get; set; } = "";
}
