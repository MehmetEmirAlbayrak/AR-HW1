using UnityEngine;
using UnityEngine.UI;

public class ObjectScenario : MonoBehaviour
{
    [SerializeField] private GameObject obj;
    [SerializeField] private  Slider s;


   


    public void Enable()
    {
        obj.SetActive(!obj.activeSelf);
    }

    public void ChangeSize()
    {
        obj.transform.localScale = Vector3.one * (s.value*50);
    }

    public void Animate()
    {
        obj.AddComponent<RotateAndBob>();
    }
}
