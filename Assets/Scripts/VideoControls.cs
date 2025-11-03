using UnityEngine;
using UnityEngine.Video;

public class VideoControls : MonoBehaviour
{
    public VideoPlayer vp;

    public void Play() => vp.Play(); 
    public void Pause() => vp.Pause();
}
