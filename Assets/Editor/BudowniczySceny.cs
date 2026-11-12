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

        var blat = Mat("Blat", new Color(0.85f, 0.72f, 0.55f));
        var drewno = Mat("Drewno", new Color(0.55f, 0.38f, 0.25f));
        var podloga = Mat("Podloga", new Color(0.75f, 0.75f, 0.72f));
        var sciana = Mat("Sciana", new Color(0.95f, 0.92f, 0.82f));
        var szyba = Mat("Szyba", new Color(0.6f, 0.85f, 1f));
        var sciezka = Mat("Sciezka", new Color(0.7f, 0.58f, 0.42f));
        var pole = Mat("Pole", new Color(0.4f, 0.7f, 0.4f));
        var miska = Mat("Miska", new Color(0.9f, 0.9f, 0.95f));

        // prefaby tworzone tylko raz, żeby nie nadpisać modeli podmienionych później
        Owad prefabOwada = Prefab<Owad>("Owad", PrimitiveType.Sphere, Vector3.one * 1.1f, new Color(0.95f, 0.85f, 0.2f));
        Pulapka prefabPulapki = Prefab<Pulapka>("Pulapka", PrimitiveType.Cylinder, new Vector3(0.7f, 0.5f, 0.7f), new Color(0.8f, 0.2f, 0.2f));

        // stół: blat na czterech nogach, pod nim podłoga
        Klocek("Blat", new Vector3(0, -0.5f, 0), new Vector3(32, 1, 24), blat, true);
        Klocek("Noga1", new Vector3(-14.5f, -5, -10.5f), new Vector3(1.2f, 8, 1.2f), drewno);
        Klocek("Noga2", new Vector3(14.5f, -5, -10.5f), new Vector3(1.2f, 8, 1.2f), drewno);
        Klocek("Noga3", new Vector3(-14.5f, -5, 10.5f), new Vector3(1.2f, 8, 1.2f), drewno);
        Klocek("Noga4", new Vector3(14.5f, -5, 10.5f), new Vector3(1.2f, 8, 1.2f), drewno);
        Klocek("Podloga", new Vector3(0, -9.25f, 4), new Vector3(70, 0.5f, 50), podloga);

        // ściana z oknem za stołem, z okna wylatują owady
        Klocek("SzybaOkna", new Vector3(-12, 5, 13.2f), new Vector3(6, 6, 0.1f), szyba);
        Klocek("RamaGora", new Vector3(-12, 8.25f, 13), new Vector3(6.5f, 0.5f, 0.6f), drewno);
        Klocek("RamaDol", new Vector3(-12, 1.75f, 13), new Vector3(6.5f, 0.5f, 0.6f), drewno);
        Klocek("RamaLewa", new Vector3(-15.25f, 5, 13), new Vector3(0.5f, 7, 0.6f), drewno);
        Klocek("RamaPrawa", new Vector3(-8.75f, 5, 13), new Vector3(0.5f, 7, 0.6f), drewno);
        Klocek("ScianaLewa", new Vector3(-27, 5, 13.5f), new Vector3(23, 30, 0.5f), sciana);
        Klocek("ScianaPrawa", new Vector3(12, 5, 13.5f), new Vector3(41, 30, 0.5f), sciana);
        Klocek("ScianaNadOknem", new Vector3(-12, 14.25f, 13.5f), new Vector3(7, 11.5f, 0.5f), sciana);
        Klocek("ScianaPodOknem", new Vector3(-12, -5, 13.5f), new Vector3(7, 13, 0.5f), sciana);

        // trasa: od okna w dół na stół i do miski
        Vector3[] punkty =
        {
            new Vector3(-12, 5, 13), new Vector3(-12, 3, 8), new Vector3(-4, 1.5f, 8),
            new Vector3(-4, 1.2f, -2), new Vector3(6, 1.5f, -2), new Vector3(6, 1.2f, -7),
            new Vector3(11, 1.2f, -7)
        };
        var trasa = new GameObject("Trasa").AddComponent<Trasa>();
        trasa.transform.SetParent(rodzic);
        for (int i = 0; i < punkty.Length; i++)
        {
            var p = new GameObject("Punkt" + (i + 1)).transform;
            p.SetParent(trasa.transform);
            p.position = punkty[i];
        }

        // ścieżka na blacie pod trasą (od punktu 2, bo wcześniej owady są w powietrzu)
        for (int i = 1; i < punkty.Length - 1; i++)
        {
            Vector3 a = punkty[i], b = punkty[i + 1];
            bool poziomo = Mathf.Abs(b.x - a.x) > Mathf.Abs(b.z - a.z);
            float dlugosc = Mathf.Abs(poziomo ? b.x - a.x : b.z - a.z) + 1.5f;
            var odcinek = Klocek("Sciezka" + i, new Vector3((a.x + b.x) / 2, 0.02f, (a.z + b.z) / 2),
                poziomo ? new Vector3(dlugosc, 0.04f, 1.5f) : new Vector3(1.5f, 0.04f, dlugosc), sciezka);
            Object.DestroyImmediate(odcinek.GetComponent<Collider>());
        }

        // miska z owocami na końcu trasy
        Klocek("Miska", new Vector3(12, 0.4f, -7), new Vector3(3.5f, 0.4f, 3.5f), miska, false, PrimitiveType.Cylinder);
        Owoc("Jablko", new Vector3(11.3f, 1.1f, -7.4f), 1.0f, new Color(0.85f, 0.1f, 0.1f));
        Owoc("Pomarancza", new Vector3(12.6f, 1.1f, -7.2f), 1.0f, new Color(1f, 0.55f, 0.1f));
        Owoc("Gruszka", new Vector3(12f, 1.1f, -6.3f), 0.9f, new Color(0.7f, 0.85f, 0.2f));
        Owoc("Sliwka", new Vector3(12.1f, 1.7f, -7f), 0.7f, new Color(0.45f, 0.15f, 0.55f));

        // dekoracje kuchenne
        Klocek("Kubek", new Vector3(-10, 0.8f, -6), new Vector3(1.2f, 0.8f, 1.2f), Mat("Kubek", new Color(0.2f, 0.45f, 0.8f)), false, PrimitiveType.Cylinder);
        Klocek("Garnek", new Vector3(10, 1.2f, 6), new Vector3(3.5f, 1.2f, 3.5f), Mat("Garnek", new Color(0.3f, 0.3f, 0.32f)), false, PrimitiveType.Cylinder);
        Klocek("Deska", new Vector3(0, 0.15f, 6), new Vector3(5, 0.3f, 3), drewno);
        Klocek("Butelka", new Vector3(-13, 1.5f, 3), new Vector3(0.8f, 1.5f, 0.8f), Mat("Butelka", new Color(0.2f, 0.6f, 0.3f)), false, PrimitiveType.Cylinder);

        // pola na pułapki obok trasy
        Vector3[] pola =
        {
            new Vector3(-8, 0.1f, 5.5f), new Vector3(-6.5f, 0.1f, 3), new Vector3(-1.5f, 0.1f, 0.5f),
            new Vector3(1, 0.1f, -4.5f), new Vector3(3.5f, 0.1f, -4.5f), new Vector3(8.5f, 0.1f, -4.5f)
        };
        for (int i = 0; i < pola.Length; i++)
        {
            var p = Klocek("Pole" + (i + 1), pola[i], new Vector3(1.5f, 0.2f, 1.5f), pole);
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

        // kamera krążąca wokół kuchni
        var kamera = Camera.main;
        if (kamera != null)
        {
            var sterowanie = kamera.GetComponent<KameraGracza>();
            if (sterowanie == null) sterowanie = kamera.gameObject.AddComponent<KameraGracza>();
            sterowanie.srodek = new Vector3(0, 0, 1);
            sterowanie.kat = 50f;
            sterowanie.obrot = 0f;
            sterowanie.odleglosc = 26f;
            Quaternion rot = Quaternion.Euler(sterowanie.kat, 0, 0);
            kamera.transform.SetPositionAndRotation(sterowanie.srodek + rot * new Vector3(0, 0, -sterowanie.odleglosc), rot);
        }

        EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
        Debug.Log("Scena testowa zbudowana");
    }

    static GameObject Klocek(string nazwa, Vector3 poz, Vector3 skala, Material m, bool zostawKolider = true, PrimitiveType ksztalt = PrimitiveType.Cube)
    {
        var go = GameObject.CreatePrimitive(ksztalt);
        go.name = nazwa;
        go.transform.SetParent(rodzic);
        go.transform.position = poz;
        go.transform.localScale = skala;
        go.GetComponent<Renderer>().sharedMaterial = m;
        if (!zostawKolider) Object.DestroyImmediate(go.GetComponent<Collider>());
        return go;
    }

    static void Owoc(string nazwa, Vector3 poz, float rozmiar, Color kolor)
    {
        Klocek(nazwa, poz, Vector3.one * rozmiar, Mat(nazwa, kolor), false, PrimitiveType.Sphere);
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
