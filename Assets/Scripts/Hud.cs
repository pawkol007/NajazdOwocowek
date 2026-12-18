using System.Collections.Generic;
using UnityEngine;

// Interfejs na ekranie: deski, karty pułapek i przyciski. Grafiki i czcionki są w Resources/UI.
// Wymiary podane są dla ekranu o wysokości 720 i skalują się razem z oknem. Dodawany przez Gra.
public class Hud : MonoBehaviour
{
    private const int KosztPulapki = 25;
    private const int KosztSpowalniajacej = 35;
    private const int KosztUlepszenia = 30;

    private static readonly Color Braz = new Color(0.30f, 0.17f, 0.09f);
    private static readonly Color JasnyBraz = new Color(0.50f, 0.33f, 0.20f);
    private static readonly Color Czerwony = new Color(0.80f, 0.16f, 0.12f);

    private readonly Dictionary<string, Texture2D> grafiki = new Dictionary<string, Texture2D>();
    private Font zwykla, gruba;
    private GUIStyle styl;

    private float Skala => Mathf.Min(Screen.height / 720f, Screen.width / 1060f);
    private float Szer => Screen.width / Skala;
    private float Wys => Screen.height / Skala;

    private Rect Panel => new Rect(10, 10, 316, 166);
    private Rect Tabliczka => new Rect(28, 160, 206, 78);
    private Rect Pasek => new Rect(10, Wys - 122, 716, 116);
    private Rect PrzyciskStart => new Rect(Szer - 254, Wys - 118, 240, 96);
    private Rect Szybkosc => new Rect(Szer - 142, 12, 128, 72);

    void Awake()
    {
        foreach (Texture2D t in Resources.LoadAll<Texture2D>("UI")) grafiki[t.name] = t;
        zwykla = Resources.Load<Font>("UI/Baloo2-Bold");
        gruba = Resources.Load<Font>("UI/Baloo2-ExtraBold");
    }

    // czy punkt ekranu (w pikselach, y od dołu) leży na interfejsie
    public bool Zawiera(Vector2 poz)
    {
        Vector2 p = new Vector2(poz.x, Screen.height - poz.y) / Skala;
        return Panel.Contains(p) || Tabliczka.Contains(p) || Pasek.Contains(p) || PrzyciskStart.Contains(p) || Szybkosc.Contains(p);
    }

    void OnGUI()
    {
        Gra gra = Gra.Instancja;
        Spawner spawner = Spawner.Instancja;
        if (gra == null) return;
        GUI.depth = -10; // nad paskami życia owadów i poziomami pułapek
        if (styl == null) styl = new GUIStyle { wordWrap = false, clipping = TextClipping.Overflow };

        RysujStan(gra, spawner);
        RysujPulapki(gra);

        if (gra.Koniec || gra.Wygrana)
        {
            RysujKoniec(gra.Wygrana);
            return;
        }

        if (gra.BrakSkrzydelek) RysujBrakSkrzydelek();
        RysujSzybkosc(gra);
        if (spawner != null) RysujFale(spawner);
    }

    // skrzydełka, życie miski i numer fali
    private void RysujStan(Gra gra, Spawner spawner)
    {
        Obraz("tabliczka", Tabliczka);
        Obraz("panel", Panel);

        Obraz("skrzydelka", new Rect(36, 30, 58, 58));
        Napis(new Rect(104, 28, 110, 44), gra.skrzydelka.ToString(), 40, Braz, TextAnchor.MiddleLeft, true);
        Napis(new Rect(104, 64, 150, 20), "Skrzydełka", 16, JasnyBraz, TextAnchor.MiddleLeft);

        Obraz("miska", new Rect(38, 92, 54, 54));
        Napis(new Rect(104, 92, 190, 28), "Miska: " + gra.zycieMiski + " / " + gra.MaxZycie, 22, Braz, TextAnchor.MiddleLeft);

        float procent = Mathf.Clamp01((float)gra.zycieMiski / gra.MaxZycie);
        Obraz("zycie_tlo", new Rect(104, 122, 190, 18));
        GUI.color = procent > 0.5f
            ? Color.Lerp(new Color(1f, 0.75f, 0.15f), new Color(0.40f, 0.80f, 0.25f), procent * 2f - 1f)
            : Color.Lerp(new Color(0.90f, 0.22f, 0.16f), new Color(1f, 0.75f, 0.15f), procent * 2f);
        GUI.DrawTextureWithTexCoords(Px(new Rect(107, 125, 184 * procent, 12)), grafiki["zycie"], new Rect(0, 0, procent, 1));
        GUI.color = Color.white;

        int liczbaFal = spawner != null ? spawner.liczbaFal : 0;
        Obraz("mucha", new Rect(50, 186, 34, 34));
        Napis(new Rect(84, 186, 130, 34), "Fala: " + gra.fala + " / " + liczbaFal, 22, Braz, TextAnchor.MiddleCenter);
    }

    // dolna deska: karty pułapek i ściągawka
    private void RysujPulapki(Gra gra)
    {
        Rect p = Pasek;
        Obraz("pasek", p);
        Karta(p.x + 24, p.y + 15, "packa", "PACKA", KosztPulapki, "LPM", gra.skrzydelka);
        Karta(p.x + 252, p.y + 15, "miod", "MIÓD (spowalnia)", KosztSpowalniajacej, "PPM", gra.skrzydelka);

        float x = p.x + 480, y = p.y + 15;
        Obraz("karta", new Rect(x, y, 212, 84));
        Napis(new Rect(x + 4, y + 5, 204, 20), "Na postawionej pułapce", 14, JasnyBraz, TextAnchor.MiddleCenter);
        Klawisz(x + 14, y + 25, 40, "LPM");
        Napis(new Rect(x + 60, y + 24, 140, 24), "Ulepsz (" + KosztUlepszenia + ")", 15, Braz, TextAnchor.MiddleLeft);
        Klawisz(x + 14, y + 50, 40, "Shift");
        Klawisz(x + 57, y + 50, 40, "LPM");
        Napis(new Rect(x + 103, y + 49, 100, 24), "Sprzedaj 50%", 15, Braz, TextAnchor.MiddleLeft);
    }

    // karta szarzeje, a cena robi się czerwona, gdy gracza nie stać
    private void Karta(float x, float y, string ikona, string nazwa, int koszt, string klawisz, int skrzydelka)
    {
        bool stac = skrzydelka >= koszt;
        if (!stac) GUI.color = new Color(0.82f, 0.80f, 0.78f);
        Obraz("karta", new Rect(x, y, 212, 84));
        Obraz(ikona, new Rect(x + 12, y + 11, 58, 58));
        Obraz("cena", new Rect(x + 76, y + 39, 68, 27));
        Obraz("skrzydelka", new Rect(x + 113, y + 40, 25, 25));
        GUI.color = Color.white;

        Napis(new Rect(x + 76, y + 11, 126, 26), nazwa, 15, Braz, TextAnchor.MiddleLeft, true);
        Napis(new Rect(x + 80, y + 39, 34, 27), koszt.ToString(), 20, stac ? Braz : Czerwony, TextAnchor.MiddleCenter, true);
        Klawisz(x + 158, y + 41, 42, klawisz);
    }

    private void RysujSzybkosc(Gra gra)
    {
        bool x2 = gra.Przyspieszenie;
        Rect r = Szybkosc;
        bool klik = Guzik(x2 ? "guzik_x2" : "guzik_x1", r);
        if (x2) Obraz("play2", new Rect(r.x + 18, r.y + 15, 44, 32));
        else Obraz("play", new Rect(r.x + 26, r.y + 15, 30, 32));
        Napis(new Rect(r.x + 62, r.y + 8, 48, 44), x2 ? "x2" : "x1", 30, Braz, TextAnchor.MiddleCenter, true);
        Klawisz(r.x + 94, r.y + 52, 28, "F");
        if (klik) gra.ZmienSzybkosc();
    }

    // przycisk startu fali, a w trakcie fali informacja o owadach
    private void RysujFale(Spawner spawner)
    {
        Rect r = PrzyciskStart;
        if (spawner.MoznaStartowac)
        {
            bool klik = Guzik("guzik_start", r);
            string napis = spawner.Fala == 0 ? "START" : "FALA " + (spawner.Fala + 1);
            Cien(new Rect(r.x + 18, r.y + 12, 154, 58), napis, 38, Color.white);
            Obraz("play", new Rect(r.x + 178, r.y + 21, 37, 40));
            Klawisz(r.x + 88, r.y + 73, 64, "Spacja");
            if (klik) spawner.StartFali();
        }
        else if (spawner.FalaTrwa)
        {
            Obraz("karta", new Rect(r.x + 14, r.y + 6, 212, 84));
            Obraz("mucha", new Rect(r.x + 26, r.y + 18, 56, 56));
            Napis(new Rect(r.x + 90, r.y + 18, 130, 28), "Fala w toku", 20, Braz, TextAnchor.MiddleLeft, true);
            Napis(new Rect(r.x + 90, r.y + 45, 130, 24), "Na stole: " + Owad.Wszystkie.Count, 17, JasnyBraz, TextAnchor.MiddleLeft);
        }
    }

    private void RysujBrakSkrzydelek()
    {
        float x = Szer / 2 - 170, y = Wys / 2 - 150;
        Obraz("karta", new Rect(x, y, 340, 84));
        Obraz("skrzydelka", new Rect(x + 22, y + 14, 52, 52));
        Napis(new Rect(x + 80, y + 4, 244, 74), "Za mało skrzydełek!", 25, Czerwony, TextAnchor.MiddleCenter, true);
    }

    private void RysujKoniec(bool wygrana)
    {
        GUI.color = new Color(0.10f, 0.05f, 0.02f, 0.55f);
        GUI.DrawTexture(new Rect(0, 0, Screen.width, Screen.height), Texture2D.whiteTexture);
        GUI.color = Color.white;

        Rect r = new Rect(Szer / 2 - 290, Wys / 2 - 128, 580, 256);
        Obraz("okno", r);
        Obraz(wygrana ? "miska" : "miska_pusta", new Rect(r.x + 44, r.y + 50, 140, 140));
        Napis(new Rect(r.x + 196, r.y + 44, 350, 60), wygrana ? "WYGRANA!" : "PRZEGRANA", 46, wygrana ? new Color(0.25f, 0.55f, 0.15f) : Czerwony, TextAnchor.MiddleCenter, true);
        Napis(new Rect(r.x + 196, r.y + 100, 350, 34), wygrana ? "Owoce obronione" : "Owady zjadły owoce", 24, Braz, TextAnchor.MiddleCenter);
        Klawisz(r.x + 276, r.y + 156, 30, "R");
        Napis(new Rect(r.x + 314, r.y + 154, 200, 28), "Zagraj ponownie", 20, JasnyBraz, TextAnchor.MiddleLeft);
    }

    // ---- pomocnicze ----

    // zamiana wymiarów projektu na piksele ekranu
    private Rect Px(Rect r)
    {
        float s = Skala;
        return new Rect(r.x * s, r.y * s, r.width * s, r.height * s);
    }

    private void Obraz(string nazwa, Rect r)
    {
        if (grafiki.TryGetValue(nazwa, out Texture2D t)) GUI.DrawTexture(Px(r), t);
    }

    // przycisk z grafiki, jaśniejszy po najechaniu
    private bool Guzik(string nazwa, Rect r)
    {
        bool nad = Px(r).Contains(Event.current.mousePosition);
        GUI.color = nad ? Color.white : new Color(0.94f, 0.94f, 0.94f);
        Obraz(nazwa, r);
        GUI.color = Color.white;
        return GUI.Button(Px(r), GUIContent.none, GUIStyle.none);
    }

    private void Klawisz(float x, float y, float szer, string napis)
    {
        Obraz(szer > 32 ? "klawisz_szeroki" : "klawisz", new Rect(x, y, szer, 25));
        Napis(new Rect(x, y, szer, 22), napis, 14, Braz, TextAnchor.MiddleCenter);
    }

    private void Napis(Rect r, string tresc, int rozmiar, Color kolor, TextAnchor wyrownanie, bool pogrubiony = false)
    {
        styl.font = pogrubiony ? gruba : zwykla;
        styl.fontSize = Mathf.Max(1, Mathf.RoundToInt(rozmiar * Skala));
        styl.alignment = wyrownanie;
        styl.normal.textColor = kolor;
        GUI.Label(Px(r), tresc, styl);
    }

    // napis z brązowym obrysem
    private void Cien(Rect r, string tresc, int rozmiar, Color kolor)
    {
        for (int i = 0; i < 8; i++)
        {
            float kat = i * Mathf.PI / 4f;
            Rect o = new Rect(r.x + Mathf.Cos(kat) * 2f, r.y + Mathf.Sin(kat) * 2f + 1f, r.width, r.height);
            Napis(o, tresc, rozmiar, Braz, TextAnchor.MiddleCenter, true);
        }
        Napis(r, tresc, rozmiar, kolor, TextAnchor.MiddleCenter, true);
    }
}
