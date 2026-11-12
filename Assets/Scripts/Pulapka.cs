using UnityEngine;

// Pułapka co jakiś czas uderza najbliższego owada w zasięgu
public class Pulapka : MonoBehaviour
{
    public float zasieg = 4f;
    public float odstepAtaku = 1f;
    public int obrazenia = 1;

    private float licznik;

    void Update()
    {
        licznik -= Time.deltaTime;
        if (licznik > 0f) return;

        Owad cel = NajblizszyOwad();
        if (cel == null) return;

        cel.Zran(obrazenia);
        licznik = odstepAtaku;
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

    // zasięg widoczny po zaznaczeniu pułapki w edytorze
    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, zasieg);
    }
}
