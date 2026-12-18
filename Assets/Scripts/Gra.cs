using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

// Stan gry: skrzydełka, życie miski, klikanie w pola (interfejs rysuje Hud)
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
    private LineRenderer kolo;            // podgląd zasięgu pułapki
    private float brakSkrzydelekDo;       // do kiedy pokazywać "Za mało skrzydełek!"
    private Hud hud;

    // dane dla interfejsu
    public int MaxZycie => maxZycie;
    public bool Przyspieszenie => przyspieszenie;
    public bool BrakSkrzydelek => Time.unscaledTime < brakSkrzydelekDo;

    void Awake()
    {
        Instancja = this;
        Time.timeScale = 1f;
        maxZycie = zycieMiski;
        kolo = StworzKolo();
        hud = gameObject.AddComponent<Hud>();
    }

    void Update()
    {
        var mysz = Mouse.current;
        var klawiatura = Keyboard.current;

        if (Koniec || Wygrana)
        {
            kolo.enabled = false;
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

        if (mysz == null) return;

        // co klatkę sprawdzamy, co jest pod myszką (pole albo pułapka)
        Vector2 poz = mysz.position.ReadValue();
        PoleNaPulapke pole = null;
        Pulapka podMysza = null;
        if (!hud.Zawiera(poz) && Physics.Raycast(Camera.main.ScreenPointToRay(poz), out RaycastHit trafienie, 200f))
        {
            pole = trafienie.collider.GetComponent<PoleNaPulapke>();
            podMysza = pole != null ? pole.Pulapka : trafienie.collider.GetComponentInParent<Pulapka>();
        }
        PokazZasieg(podMysza);

        if (pole == null) return;

        // LPM: zwykła pułapka / ulepszenie, Shift+LPM: sprzedaż, PPM: spowalniająca
        bool shift = klawiatura != null && klawiatura.shiftKey.isPressed;
        if (mysz.leftButton.wasPressedThisFrame)
        {
            if (shift) pole.Sprzedaj();
            else pole.Postaw();
        }
        else if (mysz.rightButton.wasPressedThisFrame)
            pole.PostawSpowalniajaca();
    }

    // okrąg z linii, przesuwany pod pułapkę wskazaną myszką
    private LineRenderer StworzKolo()
    {
        var lr = new GameObject("PodgladZasiegu").AddComponent<LineRenderer>();
        lr.useWorldSpace = true;
        lr.loop = true;
        lr.positionCount = 64;
        lr.widthMultiplier = 0.05f;
        lr.material = new Material(Shader.Find("Sprites/Default"));
        lr.startColor = lr.endColor = new Color(1f, 1f, 1f, 0.8f);
        lr.enabled = false;
        return lr;
    }

    private void PokazZasieg(Pulapka p)
    {
        kolo.enabled = p != null;
        if (p == null) return;

        Vector3 srodek = p.transform.position + Vector3.down * 0.45f; // tuż nad stołem
        for (int i = 0; i < kolo.positionCount; i++)
        {
            float kat = i * Mathf.PI * 2f / kolo.positionCount;
            kolo.SetPosition(i, srodek + new Vector3(Mathf.Cos(kat), 0f, Mathf.Sin(kat)) * p.zasieg);
        }
    }

    public void ZmienSzybkosc()
    {
        przyspieszenie = !przyspieszenie;
        Time.timeScale = przyspieszenie ? 2f : 1f;
    }

    public bool Zaplac(int koszt)
    {
        if (skrzydelka < koszt)
        {
            brakSkrzydelekDo = Time.unscaledTime + 1.5f;
            return false;
        }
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
}
