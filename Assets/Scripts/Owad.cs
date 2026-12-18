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
    public enum TypPrzeciwnika { Basic, Armored, Necromant, Prime, Heretic };

    private Transform[] punkty;
    private int cel;
    private bool martwy;
    private Vector3 pozycjaNaTrasie;
    private float przesuniecieBujania;
    private float maxZycie; // do paska życia

    // spowolnienie (np. od pułapki spowalniającej)
    private float czasSpowolnienia;
    private float mnoznikSpowolnienia = 1f;

    void OnEnable() { Wszystkie.Add(this); }
    void OnDisable() { Wszystkie.Remove(this); }

    public void Ustaw(Transform[] trasa, TypPrzeciwnika typPrzeciwnika)
    {
        punkty = trasa;
        pozycjaNaTrasie = punkty[0].position;
        transform.position = pozycjaNaTrasie;
        cel = 1;
        przesuniecieBujania = Random.Range(0f, 10f); // każdy owad buja się inaczej

        if (typPrzeciwnika == TypPrzeciwnika.Armored)
        {
            predkosc -= predkosc * 0.3f;
            zycie += zycie * 0.5f;
            nagroda += 2;
        }
        else if (typPrzeciwnika == TypPrzeciwnika.Heretic)
        {
            predkosc *= 1.5f;   // szybszy
            zycie *= 0.7f;      // mniej wytrzymały
            nagroda += 3;
        }

        maxZycie = zycie;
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
            Destroy(gameObject);
        }
    }

    // pasek życia nad owadem: zielony, przy końcu czerwony
    void OnGUI()
    {
        if (martwy || maxZycie <= 0f || Camera.main == null) return;
        Vector3 ekran = Camera.main.WorldToScreenPoint(transform.position + Vector3.up * 0.6f);
        if (ekran.z < 0) return;

        float procent = Mathf.Clamp01(zycie / maxZycie);
        Rect r = new Rect(ekran.x - 20, Screen.height - ekran.y - 4, 40, 7);
        GUI.color = Color.black;
        GUI.DrawTexture(r, Texture2D.whiteTexture);
        GUI.color = Color.Lerp(Color.red, Color.green, procent);
        GUI.DrawTexture(new Rect(r.x + 1, r.y + 1, (r.width - 2) * procent, r.height - 2), Texture2D.whiteTexture);
        GUI.color = Color.white;
    }
}
