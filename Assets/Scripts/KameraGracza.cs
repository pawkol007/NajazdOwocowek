using UnityEngine;
using UnityEngine.InputSystem;

// Kamera krąży wokół środka kuchni: WASD przesuwa, Q/E obraca, kółko myszy przybliża
public class KameraGracza : MonoBehaviour
{
    public Vector3 srodek = Vector3.zero;
    public float odleglosc = 26f;
    public float kat = 50f;            // nachylenie w dół
    public float obrot = 0f;           // obrót wokół środka
    public float predkoscRuchu = 12f;
    public float predkoscObrotu = 90f;
    public Vector2 limitOdleglosci = new Vector2(10f, 40f);

    void LateUpdate()
    {
        var k = Keyboard.current;
        var m = Mouse.current;

        if (k != null)
        {
            Quaternion poziomo = Quaternion.Euler(0, obrot, 0);
            Vector3 ruch = Vector3.zero;
            if (k.wKey.isPressed) ruch += poziomo * Vector3.forward;
            if (k.sKey.isPressed) ruch += poziomo * Vector3.back;
            if (k.dKey.isPressed) ruch += poziomo * Vector3.right;
            if (k.aKey.isPressed) ruch += poziomo * Vector3.left;
            srodek += ruch * predkoscRuchu * Time.unscaledDeltaTime;

            if (k.qKey.isPressed) obrot += predkoscObrotu * Time.unscaledDeltaTime;
            if (k.eKey.isPressed) obrot -= predkoscObrotu * Time.unscaledDeltaTime;
        }

        if (m != null)
        {
            float scroll = m.scroll.ReadValue().y;
            odleglosc = Mathf.Clamp(odleglosc - scroll * 0.01f, limitOdleglosci.x, limitOdleglosci.y);
        }

        Quaternion rotacja = Quaternion.Euler(kat, obrot, 0);
        transform.position = srodek + rotacja * new Vector3(0, 0, -odleglosc);
        transform.rotation = rotacja;
    }
}
