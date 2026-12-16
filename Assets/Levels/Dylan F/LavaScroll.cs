using UnityEngine;

// slowly moves the lava texture so it looks like its flowing
public class LavaScroll : MonoBehaviour
{
    public Vector2 speed = new Vector2(0.01f, 0.02f);

    Material mat;

    void Start()
    {
        mat = GetComponent<Renderer>().material;
    }

    void Update()
    {
        mat.SetTextureOffset("_BaseMap", speed * Time.time);
    }
}
