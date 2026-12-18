using System.Collections.Generic;
using UnityEngine;

// Owad leci po punktach trasy (z bujaniem góra-dół), na końcu zjada owoc z miski
public class Owad : MonoBehaviour
{
    public static readonly List<Owad> Wszystkie = new List<Owad>();

    public float predkosc = 3f;
    public float zycie = 3;
    public int nagroda = 5; // skrzydełka za pokonanie
    public int obrazeniaMisce = 1;
    public float bujanie = 0.3f; // jak mocno owad buja się w locie
    public enum TypPrzeciwnika { Basic, Armored, Necromant, Prime, Heretic, Duch };

    private Transform[] punkty;
    private int cel;
    private bool martwy;
    private Vector3 pozycjaNaTrasie;
    private float przesuniecieBujania;
    private TypPrzeciwnika typ;

    // wartości bazowe z prefaba
    private float bazaPredkosc, bazaZycie, bazaSkala;
    private int bazaNagroda, bazaObrazenia;
    private bool bazaUstawiona;

    // spowolnienie (np. od pułapki spowalniającej)
    private float czasSpowolnienia;
    private float mnoznikSpowolnienia = 1f;

    void OnEnable() { Wszystkie.Add(this); }
    void OnDisable() { Wszystkie.Remove(this); }

    void Awake()
    {
        bazaSkala = transform.localScale.x;
    }

    // odIndeksu od którego punktu trasy startujemy (duchy startują w połowie trasy),
    // start: pozycja startowa (domyślnie pierwszy punkt trasy)
    public void Ustaw(Transform[] trasa, TypPrzeciwnika typPrzeciwnika, int odIndeksu = 0, Vector3? start = null)
    {
        if (!bazaUstawiona)
        {
            bazaPredkosc = predkosc;
            bazaZycie = zycie;
            bazaNagroda = nagroda;
            bazaObrazenia = obrazeniaMisce;
            bazaUstawiona = true;
        }
        predkosc = bazaPredkosc;
        zycie = bazaZycie;
        nagroda = bazaNagroda;
        obrazeniaMisce = bazaObrazenia;
        martwy = false;
        czasSpowolnienia = 0f;
        mnoznikSpowolnienia = 1f;

        typ = typPrzeciwnika;
        punkty = trasa;
        pozycjaNaTrasie = start ?? punkty[odIndeksu].position;
        transform.position = pozycjaNaTrasie;
        cel = Mathf.Clamp(odIndeksu + 1, 1, punkty.Length - 1);
        przesuniecieBujania = Random.Range(0f, 10f); // każdy owad buja się inaczej

        switch (typ)
        {
            case TypPrzeciwnika.Armored:
                predkosc *= 0.7f;
                zycie *= 1.5f;
                nagroda += 2;
                break;
            case TypPrzeciwnika.Heretic:
                predkosc *= 1.5f;
                zycie *= 0.7f;
                nagroda += 3;
                break;
            case TypPrzeciwnika.Necromant:
                predkosc *= 0.8f;
                zycie *= 2.5f;
                obrazeniaMisce *= 2;
                nagroda += 5;
                break;
            case TypPrzeciwnika.Prime:
                predkosc *= 0.6f;
                zycie *= 8f;
                obrazeniaMisce *= 3;
                nagroda = 25;
                break;
            case TypPrzeciwnika.Duch:
                predkosc *= 1.6f;
                zycie = 1;
                nagroda = 2;
                break;
        }

        // wygląd; skala zależą od typu
        float skala = 1f;
        switch (typ)
        {
            case TypPrzeciwnika.Armored: skala = 1.1f; break;
            case TypPrzeciwnika.Heretic: skala = 0.9f; break;
            case TypPrzeciwnika.Prime: skala = 2f; break;
            case TypPrzeciwnika.Duch: skala = 0.6f; break;
        }
        transform.localScale = Vector3.one * (bazaSkala * skala);
    }

    // Wywoływane przez pułapki. Bierze najmocniejsze spowolnienie i najdłuższy czas.
    public void Spowolnij(float mnoznik, float czas)
    {
        mnoznikSpowolnienia = Mathf.Min(mnoznikSpowolnienia, mnoznik);
        czasSpowolnienia = Mathf.Max(czasSpowolnienia, czas);
    }

    void Update()
    {
        if (punkty == null || martwy) return;

        if (czasSpowolnienia > 0f)
        {
            czasSpowolnienia -= Time.deltaTime;
            if (czasSpowolnienia <= 0f) mnoznikSpowolnienia = 1f;
        }

        Vector3 dokad = punkty[cel].position;
        Vector3 kierunek = dokad - pozycjaNaTrasie;
        pozycjaNaTrasie = Vector3.MoveTowards(pozycjaNaTrasie, dokad,
            predkosc * mnoznikSpowolnienia * Time.deltaTime);

        // bujanie w locie
        float y = Mathf.Sin((Time.time + przesuniecieBujania) * 5f) * bujanie;
        transform.position = pozycjaNaTrasie + Vector3.up * y;
        if (kierunek.sqrMagnitude > 0.001f) transform.forward = kierunek;

        if (Vector3.Distance(pozycjaNaTrasie, dokad) < 0.05f)
        {
            cel++;
            if (cel >= punkty.Length)
            {
                // dotarł do miski
                martwy = true;
                Gra.Instancja.ZranMiske(obrazeniaMisce);
                Destroy(gameObject);
            }
        }
    }

    public void Zran(int ile)
    {
        if (martwy) return;
        zycie -= ile;
        if (zycie <= 0)
        {
            martwy = true;
            Gra.Instancja.DodajSkrzydelka(nagroda);
            if (typ == TypPrzeciwnika.Necromant) WygenerujDuchy();
            Destroy(gameObject);
        }
    }

    // nekromanta: po śmierci zostawia 2 duchy, które lecą dalej trasą od jego miejsca
    void WygenerujDuchy()
    {
        for (int i = 0; i < 2; i++)
        {
            Vector3 gdzie = transform.position + Vector3.right * (i * 0.4f);
            var go = Instantiate(gameObject, gdzie, Quaternion.identity);
            go.GetComponent<Owad>().Ustaw(punkty, TypPrzeciwnika.Duch, cel - 1, gdzie);
        }
    }
}
