using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

// Stan gry: skrzydełka, życie miski, klikanie w pola i interfejs na ekranie
public class Gra : MonoBehaviour
{
    public static Gra Instancja { get; private set; }

    public int skrzydelka = 50;
    public int zycieMiski = 20;
    public int fala;                      // ustawia Spawner

    public bool Koniec { get; private set; }
    public bool Wygrana { get; private set; }

    private int maxZycie;
    private bool przyspieszenie;          // gra x2
    private GUIStyle tekst, duzy, przycisk;

    // prostokąty interfejsu, żeby kliknięcie w nie nie stawiało pułapki
    private Rect panel = new Rect(15, 15, 270, 135);
    private Rect Przycisk => new Rect(Screen.width / 2 - 150, Screen.height - 95, 300, 65);
    private Rect PrzyciskSzybkosci => new Rect(Screen.width - 135, 15, 120, 55);

    void Awake()
    {
        Instancja = this;
        Time.timeScale = 1f;
        maxZycie = zycieMiski;
    }

    void Update()
    {
        var mysz = Mouse.current;
        var klawiatura = Keyboard.current;

        if (Koniec || Wygrana)
        {
            if (klawiatura != null && klawiatura.rKey.wasPressedThisFrame)
                SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
            return;
        }

        // F przełącza przyspieszenie gry
        if (klawiatura != null && klawiatura.fKey.wasPressedThisFrame)
            ZmienSzybkosc();

        // spacja startuje następną falę
        if (klawiatura != null && klawiatura.spaceKey.wasPressedThisFrame && Spawner.Instancja != null)
            Spawner.Instancja.StartFali();

        // kliknięcie w pole stawia pułapkę albo ją ulepsza
        // lewy przycisk: zwykła pułapka, prawy: spowalniająca
        if (mysz != null && (mysz.leftButton.wasPressedThisFrame || mysz.rightButton.wasPressedThisFrame))
        {
            Vector2 poz = mysz.position.ReadValue();
            if (NadInterfejsem(poz)) return;

            Ray promien = Camera.main.ScreenPointToRay(poz);
            if (Physics.Raycast(promien, out RaycastHit trafienie, 200f))
            {
                var pole = trafienie.collider.GetComponent<PoleNaPulapke>();
                if (pole != null)
                {
                    if (mysz.leftButton.wasPressedThisFrame) pole.Postaw();
                    else pole.PostawSpowalniajaca();
                }
            }
        }

    }

    private bool NadInterfejsem(Vector2 poz)
    {
        Vector2 gui = new Vector2(poz.x, Screen.height - poz.y); // GUI liczy y od góry
        return panel.Contains(gui) || Przycisk.Contains(gui) || PrzyciskSzybkosci.Contains(gui);
    }

    private void ZmienSzybkosc()
    {
        przyspieszenie = !przyspieszenie;
        Time.timeScale = przyspieszenie ? 2f : 1f;
    }

    public bool Zaplac(int koszt)
    {
        if (skrzydelka < koszt) return false;
        skrzydelka -= koszt;
        return true;
    }

    public void DodajSkrzydelka(int ile)
    {
        skrzydelka += ile;
    }

    public void ZranMiske(int ile)
    {
        if (Koniec || Wygrana) return;
        zycieMiski -= ile;
        if (zycieMiski <= 0)
        {
            zycieMiski = 0;
            Koniec = true;
            Time.timeScale = 0f;
        }
    }

    public void Wygraj()
    {
        if (Koniec) return;
        Wygrana = true;
        Time.timeScale = 0f;
    }

    void OnGUI()
    {
        if (tekst == null)
        {
            tekst = new GUIStyle(GUI.skin.label) { fontSize = 22, fontStyle = FontStyle.Bold };
            tekst.normal.textColor = Color.white;
            duzy = new GUIStyle(tekst) { fontSize = 44, alignment = TextAnchor.MiddleCenter };
            przycisk = new GUIStyle(GUI.skin.button) { fontSize = 26, fontStyle = FontStyle.Bold };
        }

        var spawner = Spawner.Instancja;
        int liczbaFal = spawner != null ? spawner.liczbaFal : 0;

        // panel z informacjami
        Ramka(panel);
        GUI.Label(new Rect(30, 22, 250, 30), "Skrzydełka: " + skrzydelka, tekst);
        GUI.Label(new Rect(30, 55, 250, 30), "Miska: " + zycieMiski + " / " + maxZycie, tekst);
        Pasek(new Rect(30, 87, 240, 12), (float)zycieMiski / maxZycie);
        GUI.Label(new Rect(30, 105, 250, 30), "Fala: " + fala + " / " + liczbaFal, tekst);

        // podpowiedź na dole ekranu
        GUI.Label(new Rect(20, Screen.height - 35, 900, 30),
            "LPM: pułapka (25)   PPM: spowalniająca (35)   Ponowne kliknięcie: ulepszenie   Spacja: start fali   F: x2", tekst);


        if (Koniec)
        {
            Komunikat("Owady zjadły owoce!");
            return;
        }
        if (Wygrana)
        {
            Komunikat("Wygrana! Owoce obronione");
            return;
        }

        // przycisk przyspieszenia w prawym górnym rogu, podświetlony gdy gra jest przyspieszona
        GUI.backgroundColor = przyspieszenie ? new Color(1f, 0.8f, 0.2f) : Color.white;
        if (GUI.Button(PrzyciskSzybkosci, przyspieszenie ? "x2 ▶▶" : "x1 ▶", przycisk)) ZmienSzybkosc();
        GUI.backgroundColor = Color.white;

        if (spawner == null) return;

        if (spawner.MoznaStartowac)
        {
            string napis = spawner.Fala == 0 ? "Start" : "Następna fala (" + (spawner.Fala + 1) + "/" + liczbaFal + ")";
            if (GUI.Button(Przycisk, napis, przycisk)) spawner.StartFali();
        }
        else if (spawner.FalaTrwa)
        {
            GUI.Label(new Rect(0, 20, Screen.width, 40), "Fala " + spawner.Fala + " w toku...", new GUIStyle(tekst) { alignment = TextAnchor.UpperCenter });
        }
    }

    // półprzezroczyste tło pod tekstem
    private void Ramka(Rect r)
    {
        GUI.color = new Color(0, 0, 0, 0.55f);
        GUI.DrawTexture(r, Texture2D.whiteTexture);
        GUI.color = Color.white;
    }

    // pasek życia miski: zielony, przy końcu czerwony
    private void Pasek(Rect r, float procent)
    {
        GUI.color = new Color(0.25f, 0.25f, 0.25f);
        GUI.DrawTexture(r, Texture2D.whiteTexture);
        GUI.color = Color.Lerp(Color.red, Color.green, procent);
        GUI.DrawTexture(new Rect(r.x, r.y, r.width * procent, r.height), Texture2D.whiteTexture);
        GUI.color = Color.white;
    }

    private void Komunikat(string tytul)
    {
        var r = new Rect(Screen.width / 2 - 300, Screen.height / 2 - 90, 600, 180);
        Ramka(r);
        GUI.Label(new Rect(r.x, r.y + 25, r.width, 60), tytul, duzy);
        GUI.Label(new Rect(r.x, r.y + 105, r.width, 40), "Wciśnij R, aby zagrać ponownie", new GUIStyle(tekst) { alignment = TextAnchor.MiddleCenter });
    }
}
