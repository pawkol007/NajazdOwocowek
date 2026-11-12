using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

// Menu Owocowki > Zbuduj scenę testową: kuchnia z klocków, trasa, pola, spawner
public static class BudowniczySceny
{
    static Transform rodzic;

    [MenuItem("Owocowki/Zbuduj scenę testową")]
    public static void Zbuduj()
    {
        var stara = GameObject.Find("ScenaTestowa");
        if (stara != null) Object.DestroyImmediate(stara);
        rodzic = new GameObject("ScenaTestowa").transform;

        var blat = Mat("Blat", new Color(0.85f, 0.75f, 0.6f));
        var sciezka = Mat("Sciezka", new Color(0.45f, 0.35f, 0.25f));
        var pole = Mat("Pole", new Color(0.4f, 0.7f, 0.4f));
        var miska = Mat("Miska", new Color(1f, 0.55f, 0.1f));

        // prefaby tworzone tylko raz, żeby nie nadpisać modeli podmienionych później
        Owad prefabOwada = Prefab<Owad>("Owad", PrimitiveType.Sphere, Vector3.one * 0.6f, new Color(0.95f, 0.85f, 0.2f));
        Pulapka prefabPulapki = Prefab<Pulapka>("Pulapka", PrimitiveType.Cylinder, new Vector3(0.7f, 0.5f, 0.7f), new Color(0.8f, 0.2f, 0.2f));

        // blat kuchenny
        var podloga = GameObject.CreatePrimitive(PrimitiveType.Plane);
        podloga.name = "Blat";
        podloga.transform.SetParent(rodzic);
        podloga.transform.localScale = new Vector3(3, 1, 3);
        podloga.GetComponent<Renderer>().sharedMaterial = blat;

        // trasa: okno -> miska
        Vector3[] punkty =
        {
            new Vector3(-12, 0.5f, 8), new Vector3(-4, 0.5f, 8), new Vector3(-4, 0.5f, -2),
            new Vector3(6, 0.5f, -2), new Vector3(6, 0.5f, -9), new Vector3(12, 0.5f, -9)
        };
        var trasa = new GameObject("Trasa").AddComponent<Trasa>();
        trasa.transform.SetParent(rodzic);
        for (int i = 0; i < punkty.Length; i++)
        {
            var p = new GameObject("Punkt" + (i + 1)).transform;
            p.SetParent(trasa.transform);
            p.position = punkty[i];
        }

        // widoczna ścieżka pod trasą
        for (int i = 0; i < punkty.Length - 1; i++)
        {
            Vector3 a = punkty[i], b = punkty[i + 1];
            var odcinek = GameObject.CreatePrimitive(PrimitiveType.Cube);
            odcinek.name = "Sciezka" + (i + 1);
            odcinek.transform.SetParent(rodzic);
            odcinek.transform.position = new Vector3((a.x + b.x) / 2, 0.03f, (a.z + b.z) / 2);
            bool poziomo = Mathf.Abs(b.x - a.x) > Mathf.Abs(b.z - a.z);
            float dlugosc = Vector3.Distance(a, b) + 1.5f;
            odcinek.transform.localScale = poziomo ? new Vector3(dlugosc, 0.05f, 1.5f) : new Vector3(1.5f, 0.05f, dlugosc);
            odcinek.GetComponent<Renderer>().sharedMaterial = sciezka;
            Object.DestroyImmediate(odcinek.GetComponent<Collider>());
        }

        // miska z owocami na końcu trasy
        var miskaObiekt = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        miskaObiekt.name = "Miska";
        miskaObiekt.transform.SetParent(rodzic);
        miskaObiekt.transform.position = new Vector3(12, 0.8f, -9);
        miskaObiekt.transform.localScale = new Vector3(2.5f, 1.5f, 2.5f);
        miskaObiekt.GetComponent<Renderer>().sharedMaterial = miska;
        Object.DestroyImmediate(miskaObiekt.GetComponent<Collider>());

        // pola na pułapki obok trasy
        Vector3[] pola =
        {
            new Vector3(-8, 0.1f, 5.5f), new Vector3(-6.5f, 0.1f, 3), new Vector3(-1.5f, 0.1f, 0.5f),
            new Vector3(1, 0.1f, -4.5f), new Vector3(3.5f, 0.1f, -5.5f), new Vector3(8.5f, 0.1f, -6.5f)
        };
        for (int i = 0; i < pola.Length; i++)
        {
            var p = GameObject.CreatePrimitive(PrimitiveType.Cube);
            p.name = "Pole" + (i + 1);
            p.transform.SetParent(rodzic);
            p.transform.position = pola[i];
            p.transform.localScale = new Vector3(1.5f, 0.2f, 1.5f);
            p.GetComponent<Renderer>().sharedMaterial = pole;
            p.AddComponent<PoleNaPulapke>().prefabPulapki = prefabPulapki;
        }

        // logika gry
        var gra = new GameObject("Gra");
        gra.transform.SetParent(rodzic);
        gra.AddComponent<Gra>();

        var spawner = new GameObject("Spawner").AddComponent<Spawner>();
        spawner.transform.SetParent(rodzic);
        spawner.prefabOwada = prefabOwada;
        spawner.trasa = trasa;

        // kamera patrzy na kuchnię z góry pod kątem
        var kamera = Camera.main;
        if (kamera != null)
        {
            kamera.transform.position = new Vector3(0, 22, -16);
            kamera.transform.rotation = Quaternion.Euler(55, 0, 0);
        }

        EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
        Debug.Log("Scena testowa zbudowana");
    }

    // tworzy prosty prefab z klocka, jeśli jeszcze go nie ma
    static T Prefab<T>(string nazwa, PrimitiveType ksztalt, Vector3 skala, Color kolor) where T : Component
    {
        if (!AssetDatabase.IsValidFolder("Assets/Prefabs"))
            AssetDatabase.CreateFolder("Assets", "Prefabs");

        string sciezka = "Assets/Prefabs/" + nazwa + ".prefab";
        var gotowy = AssetDatabase.LoadAssetAtPath<GameObject>(sciezka);
        if (gotowy != null) return gotowy.GetComponent<T>();

        var go = GameObject.CreatePrimitive(ksztalt);
        go.name = nazwa;
        go.transform.localScale = skala;
        go.GetComponent<Renderer>().sharedMaterial = Mat(nazwa, kolor);
        Object.DestroyImmediate(go.GetComponent<Collider>());
        go.AddComponent<T>();

        var prefab = PrefabUtility.SaveAsPrefabAsset(go, sciezka);
        Object.DestroyImmediate(go);
        return prefab.GetComponent<T>();
    }

    // materiał zapisany jako plik, żeby nie zniknął po zamknięciu sceny
    static Material Mat(string nazwa, Color kolor)
    {
        if (!AssetDatabase.IsValidFolder("Assets/Materialy"))
            AssetDatabase.CreateFolder("Assets", "Materialy");

        string sciezka = "Assets/Materialy/" + nazwa + ".mat";
        var mat = AssetDatabase.LoadAssetAtPath<Material>(sciezka);
        if (mat == null)
        {
            var shader = Shader.Find("Universal Render Pipeline/Lit");
            if (shader == null) shader = Shader.Find("Standard");
            mat = new Material(shader);
            AssetDatabase.CreateAsset(mat, sciezka);
        }
        mat.color = kolor;
        EditorUtility.SetDirty(mat);
        return mat;
    }
}
