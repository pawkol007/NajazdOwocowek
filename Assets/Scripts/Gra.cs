using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

// Stan gry: skrzydełka, życie miski, klikanie w pola i prosty napis na ekranie
public class Gra : MonoBehaviour
{
    public static Gra Instancja { get; private set; }

    public int skrzydelka = 50;
    public int zycieMiski = 20;
    public int fala;                      // ustawia Spawner

    public bool Koniec { get; private set; }

    void Awake()
    {
        Instancja = this;
        Time.timeScale = 1f;
    }

    void Update()
    {
        var mysz = Mouse.current;
        var klawiatura = Keyboard.current;

        if (Koniec)
        {
            if (klawiatura != null && klawiatura.rKey.wasPressedThisFrame)
                SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
            return;
        }

        // kliknięcie w pole stawia pułapkę
        if (mysz != null && mysz.leftButton.wasPressedThisFrame)
        {
            Ray promien = Camera.main.ScreenPointToRay(mysz.position.ReadValue());
            if (Physics.Raycast(promien, out RaycastHit trafienie, 200f))
            {
                var pole = trafienie.collider.GetComponent<PoleNaPulapke>();
                if (pole != null) pole.Postaw();
            }
        }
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
        if (Koniec) return;
        zycieMiski -= ile;
        if (zycieMiski <= 0)
        {
            zycieMiski = 0;
            Koniec = true;
            Time.timeScale = 0f;
        }
    }

    void OnGUI()
    {
        var styl = new GUIStyle(GUI.skin.label) { fontSize = 26 };
        GUI.Label(new Rect(20, 20, 500, 40), "Skrzydełka: " + skrzydelka, styl);
        GUI.Label(new Rect(20, 55, 500, 40), "Miska: " + zycieMiski, styl);
        GUI.Label(new Rect(20, 90, 500, 40), "Fala: " + fala, styl);

        if (Koniec)
        {
            var duzy = new GUIStyle(styl) { fontSize = 44, alignment = TextAnchor.MiddleCenter };
            GUI.Label(new Rect(0, Screen.height / 2 - 60, Screen.width, 60), "Owady zjadły owoce!", duzy);
            GUI.Label(new Rect(0, Screen.height / 2, Screen.width, 60), "Wciśnij R, aby zagrać ponownie", duzy);
        }
    }
}
