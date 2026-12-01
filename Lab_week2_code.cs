using System;
using System.Collections.Generic;

abstract class Cihaz
{
    public int Kimlik { get; set; }
    public string Ad { get; set; }
    public bool AcikMi { get; protected set; }

    protected Cihaz(int kimlik, string ad)
    {
        Kimlik = kimlik;
        Ad = ad;
        AcikMi = false;
    }

    public virtual void Ac()
    {
        AcikMi = true;
    }

    public virtual void Kapat()
    {
        AcikMi = false;
    }

    public virtual void BilgileriGoster()
    {
        Console.WriteLine($"Kimlik: {Kimlik} | Ad: {Ad} | Tür: {GetType().Name} | Durum: {(AcikMi ? "Açık" : "Kapalı")}");
    }
}

interface IAyarlanabilir
{
    void Ayarla(int hedefDeger);
}

class Lamba : Cihaz, IAyarlanabilir
{
    public int Parlaklik { get; private set; }

    public Lamba(int kimlik, string ad) : base(kimlik, ad)
    {
        Parlaklik = 50;
    }

    public override void Ac()
    {
        AcikMi = true;
        Console.WriteLine($"{Ad} açıldı. Mevcut parlaklık: %{Parlaklik}");
    }

    public override void Kapat()
    {
        AcikMi = false;
        Console.WriteLine($"{Ad} kapatıldı.");
    }

    public void Ayarla(int hedefDeger)
    {
        if (!AcikMi)
        {
            Console.WriteLine("Lamba açık değildir. Önce lambayı açınız.");
            return;
        }

        if (hedefDeger < 1 || hedefDeger > 100)
        {
            Console.WriteLine("Hedef parlaklık 1 ile 100 arasında olmalıdır.");
            return;
        }

        Parlaklik = hedefDeger;
        Console.WriteLine($"{Ad} parlaklığı %{Parlaklik} olarak ayarlandı.");
    }

    public override void BilgileriGoster()
    {
        Console.WriteLine($"Kimlik: {Kimlik} | Ad: {Ad} | Tür: Lamba | Durum: {(AcikMi ? "Açık" : "Kapalı")} | Parlaklık: %{Parlaklik}");
    }
}

class Klima : Cihaz, IAyarlanabilir
{
    public int HedefSicaklik { get; private set; }

    public Klima(int kimlik, string ad) : base(kimlik, ad)
    {
        HedefSicaklik = 24;
    }

    public override void Ac()
    {
        AcikMi = true;
        Console.WriteLine($"{Ad} çalıştırıldı. Hedef sıcaklık: {HedefSicaklik}°C");
    }

    public override void Kapat()
    {
        AcikMi = false;
        Console.WriteLine($"{Ad} durduruldu.");
    }

    public void Ayarla(int hedefDeger)
    {
        if (!AcikMi)
        {
            Console.WriteLine("Klima açık değildir. Önce klimayı açınız.");
            return;
        }

        if (hedefDeger < 16 || hedefDeger > 30)
        {
            Console.WriteLine("Hedef sıcaklık 16 ile 30 derece arasında olmalıdır.");
            return;
        }

        HedefSicaklik = hedefDeger;
        Console.WriteLine($"{Ad} sıcaklığı {HedefSicaklik}°C olarak ayarlandı.");
    }

    public override void BilgileriGoster()
    {
        Console.WriteLine($"Kimlik: {Kimlik} | Ad: {Ad} | Tür: Klima | Durum: {(AcikMi ? "Açık" : "Kapalı")} | Hedef sıcaklık: {HedefSicaklik}°C");
    }
}

class GuvenlikSistemi : Cihaz
{
    public GuvenlikSistemi(int kimlik, string ad) : base(kimlik, ad)
    {
    }

    public override void Ac()
    {
        AcikMi = true;
        Console.WriteLine($"{Ad} devreye alındı. Tüm sensörler aktif.");
    }

    public override void Kapat()
    {
        AcikMi = false;
        Console.WriteLine($"{Ad} devre dışı bırakıldı.");
    }

    public override void BilgileriGoster()
    {
        Console.WriteLine($"Kimlik: {Kimlik} | Ad: {Ad} | Tür: Güvenlik Sistemi | Durum: {(AcikMi ? "Açık" : "Kapalı")}");
    }
}

class Program
{
    static List<Cihaz> cihazlar = new List<Cihaz>();

    static void Main()
    {
        while (true)
        {
            Console.WriteLine("\n--- AKILLI EV SİSTEMİ ---");
            Console.WriteLine("1 - Cihazları Listele");
            Console.WriteLine("2 - Cihaz Ekle");
            Console.WriteLine("3 - Cihaz Aç");
            Console.WriteLine("4 - Cihaz Kapat");
            Console.WriteLine("5 - Cihaz Ayarla");
            Console.WriteLine("0 - Çıkış");
            Console.Write("Seçiminiz: ");

            string? secim = Console.ReadLine();

            switch (secim)
            {
                case "1":
                    if (cihazlar.Count == 0)
                    {
                        Console.WriteLine("Kayıtlı cihaz yok.");
                    }

                    foreach (Cihaz cihaz in cihazlar)
                    {
                        cihaz.BilgileriGoster();
                    }
                    break;
                case "2":
                    CihazEkle();
                    break;
                case "3":
                    CihazBul()?.Ac();
                    break;
                case "4":
                    CihazBul()?.Kapat();
                    break;
                case "5":
                    Cihaz? secilen = CihazBul();

                    if (secilen is IAyarlanabilir ayarlanabilir)
                    {
                        Console.Write("Yeni değer (Lamba: 1-100, Klima: 16-30): ");

                        if (int.TryParse(Console.ReadLine(), out int deger))
                        {
                            ayarlanabilir.Ayarla(deger);
                        }
                        else
                        {
                            Console.WriteLine("Geçersiz değer. Mevcut ayar korundu.");
                        }
                    }
                    else if (secilen != null)
                    {
                        Console.WriteLine("Bu cihaz ayarlanabilir değildir.");
                    }
                    break;
                case "0":
                case null:
                    return;
                default:
                    Console.WriteLine("Geçersiz seçim.");
                    break;
            }
        }
    }

    static void CihazEkle()
    {
        Console.Write("Cihaz türü (1 - Lamba, 2 - Klima, 3 - Güvenlik Sistemi): ");
        string? tur = Console.ReadLine();

        if (tur != "1" && tur != "2" && tur != "3")
        {
            Console.WriteLine("Geçersiz cihaz türü.");
            return;
        }

        Console.Write("Cihaz kimliği: ");
        if (!int.TryParse(Console.ReadLine(), out int kimlik))
        {
            Console.WriteLine("Kimlik bir tam sayı olmalıdır.");
            return;
        }

        if (cihazlar.Exists(c => c.Kimlik == kimlik))
        {
            Console.WriteLine("Bu kimliğe sahip bir cihaz zaten var.");
            return;
        }

        Console.Write("Cihaz adı: ");
        string? ad = Console.ReadLine();

        if (string.IsNullOrWhiteSpace(ad))
        {
            Console.WriteLine("Cihaz adı boş olamaz.");
            return;
        }

        Cihaz yeniCihaz;

        if (tur == "1")
        {
            yeniCihaz = new Lamba(kimlik, ad);
        }
        else if (tur == "2")
        {
            yeniCihaz = new Klima(kimlik, ad);
        }
        else
        {
            yeniCihaz = new GuvenlikSistemi(kimlik, ad);
        }

        cihazlar.Add(yeniCihaz);
        Console.WriteLine($"{ad} eklendi.");
    }

    // Kimliği kullanıcıdan alır; cihaz bulunamazsa bilgi verip null döndürür.
    static Cihaz? CihazBul()
    {
        Console.Write("Cihaz kimliği: ");
        if (!int.TryParse(Console.ReadLine(), out int kimlik))
        {
            Console.WriteLine("Kimlik bir tam sayı olmalıdır.");
            return null;
        }

        Cihaz? cihaz = cihazlar.Find(c => c.Kimlik == kimlik);

        if (cihaz == null)
        {
            Console.WriteLine("Cihaz bulunamadı.");
        }

        return cihaz;
    }
}
