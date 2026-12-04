using System.Collections;
using UnityEngine;

// Wypuszcza owady falami. Każdą falę gracz startuje przyciskiem, po ostatniej jest wygrana
public class Spawner : MonoBehaviour
{
    public static Spawner Instancja { get; private set; }

    public Owad prefabOwada;
    public Trasa trasa;
    public int liczbaFal = 5;
    public int owadowWPierwszejFali = 5;
    public int wiecejCoFale = 2;
    public float odstep = 1f;                 // sekundy między owadami
    public int opancerzoneOdFali = 4;         // od tej fali lecą opancerzone owady

    public int Fala { get; private set; }
    public bool FalaTrwa { get; private set; }
    public bool MoznaStartowac => !FalaTrwa && Fala < liczbaFal;

    private Transform[] punkty;

    void Awake() { Instancja = this; }
    void Start() { punkty = trasa.Punkty(); }

    public void StartFali()
    {
        if (MoznaStartowac) StartCoroutine(Wypusc());
    }

    IEnumerator Wypusc()
    {
        FalaTrwa = true;
        Fala++;
        Gra.Instancja.fala = Fala;

        Owad.TypPrzeciwnika typ = Fala >= opancerzoneOdFali ? Owad.TypPrzeciwnika.Armored : Owad.TypPrzeciwnika.Basic;
        int ile = owadowWPierwszejFali + (Fala - 1) * wiecejCoFale;

        for (int i = 0; i < ile; i++)
        {
            Owad owad = Instantiate(prefabOwada, punkty[0].position, Quaternion.identity);
            owad.Ustaw(punkty, typ);
            yield return new WaitForSeconds(odstep);
        }

        // fala kończy się, gdy na planszy nie ma już owadów
        while (Owad.Wszystkie.Count > 0) yield return null;

        FalaTrwa = false;
        if (Fala >= liczbaFal) Gra.Instancja.Wygraj();
    }
}
