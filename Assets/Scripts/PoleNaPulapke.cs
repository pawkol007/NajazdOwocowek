using UnityEngine;

// Pole na pułapkę: lewy przycisk stawia zwykłą pułapkę, prawy stawia spowalniającą.
// Kolejne kliknięcia (tym samym przyciskiem) ulepszają istniejącą pułapkę.
public class PoleNaPulapke : MonoBehaviour
{
    public Pulapka prefabPulapki;
    public PulapkaSpowalniajaca prefabPulapkiSpowalniajacej;
    public int koszt = 25;
    public int kosztSpowalniajacej = 35;

    private Pulapka pulapka;
    public Pulapka Pulapka => pulapka;

    public void Postaw()
    {
        if (pulapka != null)
        {
            pulapka.Ulepsz();
            return;
        }

        if (!Gra.Instancja.Zaplac(koszt)) return;
        pulapka = Instantiate(prefabPulapki, transform.position + Vector3.up * 0.5f, Quaternion.identity);
        pulapka.wydane = koszt;
    }

    public void PostawSpowalniajaca()
    {
        if (pulapka != null)
        {
            pulapka.Ulepsz();
            return;
        }

        if (prefabPulapkiSpowalniajacej == null) return;
        if (!Gra.Instancja.Zaplac(kosztSpowalniajacej)) return;
        pulapka = Instantiate(prefabPulapkiSpowalniajacej, transform.position + Vector3.up * 0.5f, Quaternion.identity);
        pulapka.wydane = kosztSpowalniajacej;
    }

    // Shift + LPM: sprzedaż pułapki, wraca połowa wydanych skrzydełek
    public void Sprzedaj()
    {
        if (pulapka == null) return;
        Gra.Instancja.DodajSkrzydelka(pulapka.wydane / 2);
        Destroy(pulapka.gameObject);
        pulapka = null;
    }
}
