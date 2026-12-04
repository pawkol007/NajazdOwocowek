using UnityEngine;

// Pułapka strzela w owada i spowalnia go. Na wyższym poziomie spowolnienie trwa dłużej.
public class PulapkaSpowalniajaca : Pulapka
{
    public float mnoznikPredkosci = 0.5f; // 0.5 = połowa prędkości
    public float bazowyCzasSpowolnienia = 2f;
    public float dodatkowyCzasZaPoziom = 0.5f;

    protected override void Atakuj(Owad cel)
    {
        Pocisk.Wystrzel(transform.position + Vector3.up * 0.5f, cel, obrazenia, kolorPocisku, 0.2f + 0.05f * poziom);

        float czas = bazowyCzasSpowolnienia + dodatkowyCzasZaPoziom * (poziom - 1);
        cel.Spowolnij(mnoznikPredkosci, czas);
    }
}
