using UnityEngine;
[RequireComponent(typeof(Camera))]
public class CCTVCamera : MonoBehaviour
{
    public RenderTexture cctvRenderTexture;
    private Camera cam;
    void Awake()
    {
        cam = GetComponent<Camera>();
        cam.targetTexture = cctvRenderTexture;
        cam.tag = "Untagged";
        if (cctvRenderTexture == null)
        {
            Debug.LogError("CCTV Render Texture is missing on " + gameObject.name);
            cam.enabled = false;
        }
    }
}