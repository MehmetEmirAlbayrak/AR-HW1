using UnityEngine;

public class ButtonFeature : MonoBehaviour
{
    private static int index;

    private void Awake()
    {
        index = 0;
    }

    public void ClickNextButton()
    {
        index = (index + 1) % ObjectSelect.GetObjectCount();
    }

    public void ClickPrevButton()
    {
        index = (index - 1) % ObjectSelect.GetObjectCount();
    }

    public static int GetIndex() {  return index; }
}
