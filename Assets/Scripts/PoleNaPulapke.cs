using UnityEngine;

// Pole na pułapkę: pierwsze kliknięcie stawia pułapkę, kolejne ją ulepszają
public class PoleNaPulapke : MonoBehaviour
{
    public Pulapka prefabPulapki;
    public int koszt = 25;

    private Pulapka pulapka;

    public void Postaw()
    {
        if (pulapka != null)
        {
            pulapka.Ulepsz();
            return;
        }

        if (!Gra.Instancja.Zaplac(koszt)) return;
        pulapka = Instantiate(prefabPulapki, transform.position + Vector3.up * 0.5f, Quaternion.identity);
    }
}
