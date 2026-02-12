// https://docs.unity3d.com/ScriptReference/Resources.Load.html

using UnityEngine;

public class Material : MonoBehaviour
{
    public static void Set(GameObject g, Color? color, string texFileName)
    {
        MeshRenderer m;

        if (g.transform.childCount == 0) return;
        if (g.transform.GetChild(0).TryGetComponent<MeshRenderer>(out m))
        {
            for (int q = 0; q < m.materials.Length; q++)
            {
                if (color != null)
                    m.materials[q].color = (Color)color;

                if (texFileName != "")
                {
                    Texture tex = Resources.Load<Texture>(texFileName);
                    m.materials[q].mainTexture = tex;
                }
            }
        }
    }
}
