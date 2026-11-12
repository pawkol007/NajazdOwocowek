using UnityEngine;

// Pole, na którym po kliknięciu staje pułapka (jeśli gracza na nią stać)
public class PoleNaPulapke : MonoBehaviour
{
    public Pulapka prefabPulapki;
    public int koszt = 25;

    private bool zajete;

    public void Postaw()
    {
        if (zajete || !Gra.Instancja.Zaplac(koszt)) return;

        Instantiate(prefabPulapki, transform.position + Vector3.up * 0.5f, Quaternion.identity);
        zajete = true;
    }
}
