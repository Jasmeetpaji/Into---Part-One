using UnityEngine;
[RequireComponent(typeof(Camera))]
public class CCTVCamera : MonoBehaviour
{
    public RenderTexture cctvRenderTexture;
    private Camera cam;
    void Awake()
    {
        cam = GetComponent<Camera>();
        if (cctvRenderTexture == null)
        {
            Debug.LogError("CCTV Render Texture missing!");
            cam.enabled = false;
            return;
        }
        cam.targetTexture = cctvRenderTexture;
        cam.tag = "Untagged";
        AudioListener audioListener = GetComponent<AudioListener>();
        if (audioListener != null)
            audioListener.enabled = false;
    }
    void Start()
    {
        cam.targetTexture = cctvRenderTexture;
    }
}