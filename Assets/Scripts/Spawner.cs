using System.Collections;
using UnityEngine;

// Wypuszcza owady falami, każda fala jest trochę większa
public class Spawner : MonoBehaviour
{
    public Owad prefabOwada;
    public Trasa trasa;
    public int owadowWPierwszejFali = 5;
    public int wiecejCoFale = 2;
    public float odstep = 1f;                // sekundy między owadami
    public float przerwaMiedzyFalami = 5f;

    IEnumerator Start()
    {
        Transform[] punkty = trasa.Punkty();
        int fala = 0;

        yield return new WaitForSeconds(2f);

        while (true)
        {
            fala++;
            Gra.Instancja.fala = fala;

            if (fala > 5)
            {
                int ile = owadowWPierwszejFali + (fala - 4) * wiecejCoFale;
                for (int i = 0; i < ile; i++)
                {
                    Owad owad = Instantiate(prefabOwada, punkty[0].position, Quaternion.identity);
                    owad.Ustaw(punkty, Owad.TypPrzeciwnika.Armored);
                    yield return new WaitForSeconds(odstep);
                }
            }

            else
            {
                int ile = owadowWPierwszejFali + (fala - 1) * wiecejCoFale;
                for (int i = 0; i < ile; i++)
                {
                    Owad owad = Instantiate(prefabOwada, punkty[0].position, Quaternion.identity);
                    owad.Ustaw(punkty, Owad.TypPrzeciwnika.Basic);
                    yield return new WaitForSeconds(odstep);
                }
            }

            yield return new WaitForSeconds(przerwaMiedzyFalami);
        }
    }
}
