using UnityEngine;
using UnityEngine.Rendering;

// Pocisk leci od pułapki do owada i zadaje obrażenia dopiero po trafieniu
public class Pocisk : MonoBehaviour
{
    public float predkosc = 18f;

    private Owad cel;
    private int obrazenia;

    public static void Wystrzel(Vector3 skad, Owad cel, int obrazenia, Color kolor, float rozmiar)
    {
        var go = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        go.name = "Pocisk";
        Destroy(go.GetComponent<Collider>());
        go.transform.position = skad;
        go.transform.localScale = Vector3.one * rozmiar;

        var rend = go.GetComponent<Renderer>();
        rend.material.color = kolor;
        rend.shadowCastingMode = ShadowCastingMode.Off;

        var pocisk = go.AddComponent<Pocisk>();
        pocisk.cel = cel;
        pocisk.obrazenia = obrazenia;
    }

    void Update()
    {
        // owad zginął albo doleciał do miski, zanim pocisk trafił
        if (cel == null)
        {
            Destroy(gameObject);
            return;
        }

        Vector3 dokad = cel.transform.position;
        transform.position = Vector3.MoveTowards(transform.position, dokad, predkosc * Time.deltaTime);

        if ((transform.position - dokad).sqrMagnitude < 0.04f)
        {
            cel.Zran(obrazenia);
            Destroy(gameObject);
        }
    }
}
