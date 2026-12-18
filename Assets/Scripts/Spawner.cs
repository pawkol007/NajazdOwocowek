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
    public float odstep = 1f; // sekundy między owadami
    public int opancerzoneOdFali = 4; // od tej fali lecą opancerzone owady
    public int herezjaOdFali = 3; // od tej fali pojawiają się heretycy
    public int coIleHeretyk = 3; // co który owad jest heretykiem
    public int nekromanciOdFali = 4; // od tej fali pojawiają się nekromanty
    public int coIleNekromant = 4; // co który owad jest nekromantą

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

        Owad.TypPrzeciwnika typBazowy = Fala >= opancerzoneOdFali ? Owad.TypPrzeciwnika.Armored : Owad.TypPrzeciwnika.Basic;
        int ile = owadowWPierwszejFali + (Fala - 1) * wiecejCoFale;

        for (int i = 0; i < ile; i++)
        {
            Owad.TypPrzeciwnika typ = typBazowy;
            if (Fala >= herezjaOdFali && coIleHeretyk > 0 && i % coIleHeretyk == coIleHeretyk - 1)
                typ = Owad.TypPrzeciwnika.Heretic;
            if (Fala >= nekromanciOdFali && coIleNekromant > 0 && i % coIleNekromant == coIleNekromant - 1)
                typ = Owad.TypPrzeciwnika.Necromant;
            if (Fala == liczbaFal && i == ile - 1)
                typ = Owad.TypPrzeciwnika.Prime; // boss: ostatni owad ostatniej fali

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
