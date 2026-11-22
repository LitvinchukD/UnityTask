using UnityEngine;
using UTask;

public class Test : MonoBehaviour
{
    private async void Start()
    {
        await Method();
    }

    private async UnityTask Method()
    {
        Debug.Log("Frame: " + Time.frameCount);
        await UnityTask.DelayFrame(50, default);
        Debug.Log("Frame: " + Time.frameCount);
    }
}
