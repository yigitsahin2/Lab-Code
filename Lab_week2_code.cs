using System;

abstract class Cihaz
{
    public int Kimlik { get; set; }
    public string Ad { get; set; }
    public string Tur { get; set; } // enum yerine string yapıldı
    public bool AcikMi { get; private set; }

    public Cihaz(int kimlik, string ad, string tur)
    {
        Kimlik = kimlik;
        Ad = ad;
        Tur = tur;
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
        Console.WriteLine($"Kimlik: {Kimlik} | Ad: {Ad} | Tür: {Tur} | Durum: {(AcikMi ? "Açık" : "Kapalı")}");
    }
}

interface IAyarlanabilir
{
    void Ayarla(int hedefDeger);
}

class Lamba : Cihaz, IAyarlanabilir
{
    public int Parlaklik { get; set; }

    // base yapıcı metoduna tür bilgisi string olarak gönderildi
    public Lamba(int kimlik, string ad) : base(kimlik, ad, "Lamba")
    {
        Parlaklik = 50;
    }

    public override void Ac()
    {
        base.Ac();
        Console.WriteLine($"{Ad} açıldı. Mevcut parlaklık: %{Parlaklik}");
    }

    public override void Kapat()
    {
        base.Kapat();
        Console.WriteLine($"{Ad} kapatıldı.");
    }

    public void Ayarla(int hedefDeger)
    {
        if (AcikMi == true)
        {
            if (hedefDeger >= 0 && hedefDeger <= 100)
            {
                Parlaklik = hedefDeger;
                Console.WriteLine($"{Ad} parlaklığı %{Parlaklik} olarak ayarlandı.");
            }
            else
            {
                Console.WriteLine("Hedef parlaklık 0 ile 100 arasında olmalıdır.");
            }
        }
        else
        {
            Console.WriteLine("Lamba açık değildir. Önce lambayı açınız.");
        }
    }
}

class Klima : Cihaz, IAyarlanabilir
{
    public int HedefDeger { get; set; }

    public Klima(int kimlik, string ad) : base(kimlik, ad, "Klima")
    {
        HedefDeger = 24;
    }

    public override void Ac()
    {
        base.Ac();
        Console.WriteLine($"{Ad} çalıştırıldı. Hedef sıcaklık: {HedefDeger}°C");
    }

    public override void Kapat()
    {
        base.Kapat();
        Console.WriteLine($"{Ad} durduruldu.");
    }

    public void Ayarla(int hedefDeger)
    {
        if (AcikMi == true)
        {
            if (hedefDeger >= 16 && hedefDeger <= 30)
            {
                HedefDeger = hedefDeger;
                Console.WriteLine($"{Ad} sıcaklığı {HedefDeger}°C olarak ayarlandı.");
            }
            else
            {
                Console.WriteLine("Hedef sıcaklık 16 ile 30 derece arasında olmalıdır.");
            }
        }
        else
        {
            Console.WriteLine("Klima açık değildir. Önce klimayı açınız.");
        }
    }
}

class GuvenlikSistemi : Cihaz
{
    public GuvenlikSistemi(int kimlik, string ad) : base(kimlik, ad, "Güvenlik Sistemi")
    {
    }

    public override void Ac()
    {
        base.Ac();
        Console.WriteLine($"{Ad} devreye alındı. Tüm sensörler aktif.");
    }

    public override void Kapat()
    {
        base.Kapat();
        Console.WriteLine($"{Ad} devre dışı bırakıldı.");
    }
}
