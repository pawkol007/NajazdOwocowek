using System.Collections.Generic;
using UnityEngine;

// Owad leci po punktach trasy, na końcu zjada owoc z miski
public class Owad : MonoBehaviour
{
    public static readonly List<Owad> Wszystkie = new List<Owad>();

    public float predkosc = 3f;
    public int zycie = 3;
    public int nagroda = 5;          // skrzydełka za pokonanie
    public int obrazeniaMisce = 1;

    private Transform[] punkty;
    private int cel;
    private bool martwy;

    void OnEnable() { Wszystkie.Add(this); }
    void OnDisable() { Wszystkie.Remove(this); }

    public void Ustaw(Transform[] trasa)
    {
        punkty = trasa;
        transform.position = punkty[0].position;
        cel = 1;
    }

    void Update()
    {
        if (punkty == null || martwy) return;

        Vector3 dokad = punkty[cel].position;
        transform.position = Vector3.MoveTowards(transform.position, dokad, predkosc * Time.deltaTime);
        if (dokad != transform.position) transform.forward = dokad - transform.position;

        if (Vector3.Distance(transform.position, dokad) < 0.05f)
        {
            cel++;
            if (cel >= punkty.Length)
            {
                // dotarł do miski
                martwy = true;
                Gra.Instancja.ZranMiske(obrazeniaMisce);
                Destroy(gameObject);
            }
        }
    }

    public void Zran(int ile)
    {
        if (martwy) return;
        zycie -= ile;
        if (zycie <= 0)
        {
            martwy = true;
            Gra.Instancja.DodajSkrzydelka(nagroda);
            Destroy(gameObject);
        }
    }
}
