using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

using CetContact.Data;
using CetContact.Helpers;
using CetContact.Models;

namespace CetContact.ViewModels;

public partial class ContactViewModel : ObservableObject
{
    private readonly CetContactDatabase _database;

    public ContactViewModel(CetContactDatabase database)
    {
        _database = database;
        LoadContacts();
    }

    // ekrandaki kişi listesi
    public ObservableCollection<PhoneContact> Contacts { get; } = [];

    // formda düzenlenen kişinin numaraları
    public ObservableCollection<TelefonNo> Telefonlar { get; } = [];

    [ObservableProperty]
    public partial string SearchText { get; set; } = "";

    [ObservableProperty]
    public partial string Name { get; set; } = "";

    // eklenecek yeni numaranın yazıldığı kutu
    [ObservableProperty]
    public partial string Phone { get; set; } = "";

    [ObservableProperty]
    public partial string Email { get; set; } = "";

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(SaveButtonText))]
    public partial PhoneContact? SelectedContact { get; set; }

    public string SaveButtonText => SelectedContact == null ? "Add" : "Update";

    // arama kutusu her değiştiğinde listeyi yeniden filtrele
    partial void OnSearchTextChanged(string value)
    {
        LoadContacts();
    }

    // telefon kutusuna rakam dışında bir şey yazılırsa sil ve uyar
    partial void OnPhoneChanged(string value)
    {
        try
        {
            if (string.IsNullOrEmpty(value))
                return;

            if (!Validator.IsNumeric(value))
            {
                Phone = Validator.OnlyDigits(value);
                _ = ShowAlert("Geçersiz giriş", "Telefon numarasına sadece rakam girebilirsiniz.");
            }
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine("Telefon kontrol hatası: " + ex.Message);
        }
    }

    // listeden kişi seçilince bilgilerini forma doldur
    partial void OnSelectedContactChanged(PhoneContact? value)
    {
        try
        {
            Name = value?.Name ?? "";
            Email = value?.Email ?? "";
            Phone = "";

            Telefonlar.Clear();
            if (value != null)
            {
                foreach (var t in value.Telefonlar)
                    Telefonlar.Add(new TelefonNo { Numara = t.Numara });
            }
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine("Seçim hatası: " + ex.Message);
        }
    }

    private void LoadContacts()
    {
        try
        {
            Contacts.Clear();
            foreach (var contact in _database.Search(SearchText))
                Contacts.Add(contact);
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine("Liste yüklenemedi: " + ex.Message);
        }
    }

    // ekranda uyarı penceresi gösterir
    private async Task ShowAlert(string title, string message)
    {
        try
        {
            var page = Application.Current?.Windows.FirstOrDefault()?.Page;
            if (page != null)
                await page.DisplayAlertAsync(title, message, "Tamam");
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine("Uyarı gösterilemedi: " + ex.Message);
        }
    }

    // evet/hayır sorusu sorar
    private async Task<bool> AskQuestion(string title, string message)
    {
        try
        {
            var page = Application.Current?.Windows.FirstOrDefault()?.Page;
            if (page != null)
                return await page.DisplayAlertAsync(title, message, "Evet", "Hayır");
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine("Soru gösterilemedi: " + ex.Message);
        }
        return false;
    }

    // telefon kutusundaki numarayı listeye ekler, eklenemezse false döner
    private async Task<bool> TryAddPhone()
    {
        try
        {
            string numara = Phone.Trim();

            if (!Validator.IsNumeric(numara))
            {
                await ShowAlert("Geçersiz numara", "Telefon numarası sadece rakamlardan oluşmalı.");
                return false;
            }

            if (!Validator.IsValidPhone(numara))
            {
                await ShowAlert("Geçersiz numara", "Telefon numarası 7 ile 15 hane arasında olmalı.");
                return false;
            }

            foreach (var t in Telefonlar)
            {
                if (t.Numara == numara)
                {
                    await ShowAlert("Tekrar eden numara", "Bu numara zaten listede var.");
                    return false;
                }
            }

            Telefonlar.Add(new TelefonNo { Numara = numara });
            Phone = "";
            return true;
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine("Numara eklenemedi: " + ex.Message);
            await ShowAlert("Hata", "Numara eklenirken bir hata oluştu.");
            return false;
        }
    }

    [RelayCommand]
    private async Task AddTelefon()
    {
        if (string.IsNullOrWhiteSpace(Phone))
        {
            await ShowAlert("Eksik bilgi", "Önce bir telefon numarası yazın.");
            return;
        }

        await TryAddPhone();
    }

    [RelayCommand]
    private void RemoveTelefon(TelefonNo? telefon)
    {
        try
        {
            if (telefon != null)
                Telefonlar.Remove(telefon);
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine("Numara silinemedi: " + ex.Message);
        }
    }

    [RelayCommand]
    private async Task Save()
    {
        try
        {
            // isim zorunlu
            if (string.IsNullOrWhiteSpace(Name))
            {
                await ShowAlert("Eksik bilgi", "İsim alanı boş bırakılamaz.");
                return;
            }

            // kutuda eklenmemiş bir numara kaldıysa onu da ekle
            if (!string.IsNullOrWhiteSpace(Phone))
            {
                bool eklendi = await TryAddPhone();
                if (!eklendi) return;
            }

            // en az bir numara zorunlu
            if (Telefonlar.Count == 0)
            {
                await ShowAlert("Eksik bilgi", "En az bir telefon numarası eklemelisiniz.");
                return;
            }

            // email yazıldıysa formatı doğru olmalı
            if (!string.IsNullOrWhiteSpace(Email) && !Validator.IsValidEmail(Email))
            {
                await ShowAlert("Geçersiz email", "Lütfen geçerli bir email girin. Örnek: kullanici@site.com");
                return;
            }

            var contact = new PhoneContact
            {
                Name = Name.Trim(),
                Email = Email.Trim(),
                Telefonlar = Telefonlar.ToList()
            };

            bool basarili;
            if (SelectedContact == null)
            {
                basarili = _database.AddContact(contact);
            }
            else
            {
                contact.Id = SelectedContact.Id;
                basarili = _database.Update(contact);
            }

            if (!basarili)
            {
                await ShowAlert("Hata", "Kişi kaydedilemedi. Lütfen tekrar deneyin.");
                return;
            }

            LoadContacts();
            Clear();
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine("Kaydetme hatası: " + ex.Message);
            await ShowAlert("Hata", "Kaydederken beklenmeyen bir hata oluştu.");
        }
    }

    [RelayCommand]
    private async Task Delete()
    {
        try
        {
            if (SelectedContact == null)
            {
                await ShowAlert("Uyarı", "Silmek için önce listeden bir kişi seçin.");
                return;
            }

            bool onay = await AskQuestion("Sil", SelectedContact.Name + " silinsin mi?");
            if (!onay) return;

            bool basarili = _database.Delete(SelectedContact.Id);
            if (!basarili)
            {
                await ShowAlert("Hata", "Kişi silinemedi.");
                return;
            }

            LoadContacts();
            Clear();
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine("Silme hatası: " + ex.Message);
            await ShowAlert("Hata", "Silerken beklenmeyen bir hata oluştu.");
        }
    }

    [RelayCommand]
    private void Clear()
    {
        try
        {
            SelectedContact = null;
            Name = "";
            Phone = "";
            Email = "";
            Telefonlar.Clear();
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine("Temizleme hatası: " + ex.Message);
        }
    }
}
