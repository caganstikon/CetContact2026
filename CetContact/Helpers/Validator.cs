using System.Text.RegularExpressions;

namespace CetContact.Helpers;

// giriş kontrolleri için küçük yardımcı sınıf
public static class Validator
{
    // sadece rakam mı?
    public static bool IsNumeric(string? text)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(text))
                return false;

            foreach (char c in text)
            {
                if (!char.IsDigit(c))
                    return false;
            }
            return true;
        }
        catch
        {
            return false;
        }
    }

    // telefon numarası 7 ile 15 hane arasında ve sadece rakam olmalı
    public static bool IsValidPhone(string? text)
    {
        try
        {
            if (!IsNumeric(text))
                return false;

            return text!.Length >= 7 && text.Length <= 15;
        }
        catch
        {
            return false;
        }
    }

    // ornek@site.com gibi bir format mı?
    public static bool IsValidEmail(string? text)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(text))
                return false;

            return Regex.IsMatch(text.Trim(), @"^[^@\s]+@[^@\s]+\.[a-zA-Z]{2,}$");
        }
        catch
        {
            return false;
        }
    }

    // metinden rakam olmayan karakterleri atar
    public static string OnlyDigits(string? text)
    {
        try
        {
            if (text == null) return "";

            string sonuc = "";
            foreach (char c in text)
            {
                if (char.IsDigit(c))
                    sonuc += c;
            }
            return sonuc;
        }
        catch
        {
            return "";
        }
    }
}
