using CetContact.Models;
namespace CetContact.Data;
using SQLite;

public class CetContactDatabase
{
    private SQLiteConnection? db;

    private void CreateDatabase()
    {
        try
        {
            var path = Path.Combine(FileSystem.AppDataDirectory, "contacts.db3");
            db = new SQLiteConnection(path);
            db.CreateTable<PhoneContact>();
            db.CreateTable<TelefonNo>();   // telefon numaraları için ayrı tablo
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine("Veritabanı açılamadı: " + ex.Message);
        }
    }

    public CetContactDatabase()
    {
        CreateDatabase();
    }

    // bir kişinin numaralarını getirir
    private List<TelefonNo> GetTelefonlar(int contactId)
    {
        try
        {
            if (db == null) return new List<TelefonNo>();
            return db.Table<TelefonNo>().Where(t => t.ContactId == contactId).ToList();
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine("Telefonlar okunamadı: " + ex.Message);
            return new List<TelefonNo>();
        }
    }

    // bir kişinin numaralarını kaydeder (Add ve Update içindeki try-catch'ten çağrılıyor)
    private void SaveTelefonlar(int contactId, List<TelefonNo> telefonlar)
    {
        if (db == null) return;

        // önce eski numaraları sil
        db.Table<TelefonNo>().Delete(t => t.ContactId == contactId);

        // sonra yenilerini ekle
        foreach (var t in telefonlar)
        {
            db.Insert(new TelefonNo { ContactId = contactId, Numara = t.Numara });
        }
    }

    public List<PhoneContact> GetAll()
    {
        try
        {
            if (db == null) return new List<PhoneContact>();

            var list = db.Table<PhoneContact>().OrderBy(p => p.Name).ToList();

            // her kişinin numaralarını da doldur
            foreach (var c in list)
                c.Telefonlar = GetTelefonlar(c.Id);

            return list;
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine("GetAll hatası: " + ex.Message);
            return new List<PhoneContact>();
        }
    }

    public bool AddContact(PhoneContact contact)
    {
        try
        {
            if (db == null) return false;

            db.Insert(contact);   // Insert'ten sonra contact.Id otomatik dolar
            SaveTelefonlar(contact.Id, contact.Telefonlar);
            return true;
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine("Ekleme hatası: " + ex.Message);
            return false;
        }
    }

    public bool Update(PhoneContact contact)
    {
        try
        {
            if (db == null) return false;

            db.Update(contact);
            SaveTelefonlar(contact.Id, contact.Telefonlar);
            return true;
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine("Güncelleme hatası: " + ex.Message);
            return false;
        }
    }

    public bool Delete(int id)
    {
        try
        {
            if (db == null) return false;

            // önce kişinin numaralarını, sonra kişiyi sil
            db.Table<TelefonNo>().Delete(t => t.ContactId == id);
            db.Delete<PhoneContact>(id);
            return true;
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine("Silme hatası: " + ex.Message);
            return false;
        }
    }

    // tek kutudan arama: isim, email ve bütün numaralarda arar
    public List<PhoneContact> Search(string text)
    {
        try
        {
            var hepsi = GetAll();

            if (string.IsNullOrWhiteSpace(text))
                return hepsi;

            text = text.Trim().ToLower();
            var sonuc = new List<PhoneContact>();

            foreach (var c in hepsi)
            {
                bool bulundu = false;

                if (c.Name != null && c.Name.ToLower().Contains(text))
                    bulundu = true;

                if (c.Email != null && c.Email.ToLower().Contains(text))
                    bulundu = true;

                foreach (var t in c.Telefonlar)
                {
                    if (t.Numara.Contains(text))
                        bulundu = true;
                }

                if (bulundu)
                    sonuc.Add(c);
            }

            return sonuc;
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine("Arama hatası: " + ex.Message);
            return new List<PhoneContact>();
        }
    }
}
