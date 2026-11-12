using UnityEngine;

// Trasa owadów: kolejne dzieci tego obiektu to punkty, ostatni to miska
public class Trasa : MonoBehaviour
{
    public Transform[] Punkty()
    {
        var punkty = new Transform[transform.childCount];
        for (int i = 0; i < punkty.Length; i++) punkty[i] = transform.GetChild(i);
        return punkty;
    }

    // linia trasy widoczna w oknie Scene
    void OnDrawGizmos()
    {
        Gizmos.color = Color.yellow;
        for (int i = 0; i < transform.childCount - 1; i++)
            Gizmos.DrawLine(transform.GetChild(i).position, transform.GetChild(i + 1).position);
    }
}
