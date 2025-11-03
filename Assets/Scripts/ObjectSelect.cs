using UnityEngine;

[System.Serializable]
public class Row
{
    public GameObject[] values;
}


public class ObjectSelect : MonoBehaviour
{
    
    [SerializeField] private Row[] objects;
    public static int count;
    int current = 0;

    void Start()
    {
        count = objects.Length;
        Show(current);
    }

    public void Show(int x)
    {
        // hepsini kapat
        foreach (var row in objects)
            foreach (var obj in row.values)
                obj.SetActive(false);

        // seçili row'u aç
        foreach (var obj in objects[x].values)
            obj.SetActive(true);
    }

    public void Next()
    {
        current = (current + 1) % count;
        Show(current);
    }

    public void Prev()
    {
        current = (current - 1 + count) % count;
        Show(current);
    }

    public static int GetObjectCount() => count;
}
