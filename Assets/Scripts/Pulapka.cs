using UnityEngine;

// Pułapka co jakiś czas strzela w najbliższego owada w zasięgu, można ją ulepszyć
public class Pulapka : MonoBehaviour
{
    public float zasieg = 4f;
    public float odstepAtaku = 1f;
    public int obrazenia = 1;
    public Color kolorPocisku = new Color(1f, 0.55f, 0.1f);

    public int poziom = 1;
    public int maxPoziom = 3;
    public int kosztUlepszenia = 30;
    public int wydane; // koszt postawienia + ulepszeń, połowa wraca przy sprzedaży
    public float predkoscObrotu = 10f;

    private float licznik;
    private Animator animator;

    void Start()
    {
        animator = GetComponentInChildren<Animator>();
    }

    void Update()
    {
        licznik -= Time.deltaTime;

        Owad cel = NajblizszyOwad();
        if (cel == null) return;

        ObrocDoCelu(cel);

        if (licznik > 0f) return;

        Atakuj(cel);
        licznik = odstepAtaku;
    }

    // Domyślny atak: pocisk zadający obrażenia. Podklasy mogą to nadpisać.
    protected virtual void Atakuj(Owad cel)
    {
        // Uruchomienie animacji strzału
        if (animator != null)
        {
            animator.SetTrigger("Atak");
        }
        // pocisk większy na wyższym poziomie
        Pocisk.Wystrzel(transform.position + Vector3.up * 0.5f, cel, obrazenia, kolorPocisku, 0.2f + 0.05f * poziom);
    }

    private void ObrocDoCelu(Owad cel)
    {
        Vector3 kierunek = cel.transform.position - transform.position;
        kierunek.y = 0f;

        if (kierunek.sqrMagnitude < 0.001f) return;

        Quaternion docelowyObrot = Quaternion.LookRotation(kierunek);
        transform.rotation = Quaternion.Slerp(transform.rotation, docelowyObrot, Time.deltaTime * predkoscObrotu);
    }

    public void Ulepsz()
    {
        if (poziom >= maxPoziom || !Gra.Instancja.Zaplac(kosztUlepszenia)) return;

        wydane += kosztUlepszenia;
        poziom++;
        obrazenia++;
        odstepAtaku *= 0.8f;
        zasieg += 0.5f;

        // ulepszona pułapka jest większa i jaśniejsza
        transform.localScale *= 1.15f;
        var rend = GetComponentInChildren<Renderer>();
        if (rend != null) rend.material.color = Color.Lerp(rend.material.color, Color.yellow, 0.35f);
    }

    private Owad NajblizszyOwad()
    {
        Owad najblizszy = null;
        float najmniejsza = zasieg;
        foreach (Owad owad in Owad.Wszystkie)
        {
            float odleglosc = Vector3.Distance(transform.position, owad.transform.position);
            if (odleglosc <= najmniejsza)
            {
                najmniejsza = odleglosc;
                najblizszy = owad;
            }
        }
        return najblizszy;
    }

    // poziom pułapki nad nią na ekranie
    void OnGUI()
    {
        Vector3 ekran = Camera.main.WorldToScreenPoint(transform.position + Vector3.up * 1.2f);
        if (ekran.z < 0) return;

        string tekst = poziom >= maxPoziom ? "MAX" : "Poz. " + poziom;
        var styl = new GUIStyle(GUI.skin.label) { fontSize = 18, fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleCenter };
        GUI.Label(new Rect(ekran.x - 40, Screen.height - ekran.y - 12, 80, 24), tekst, styl);
    }

    // zasięg widoczny po zaznaczeniu pułapki w edytorze
    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, zasieg);
    }
}
