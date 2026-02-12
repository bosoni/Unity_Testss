// https://docs.unity3d.com/ScriptReference/Collider.Raycast.html
// http://gyanendushekhar.com/2018/09/16/change-material-and-its-properties-at-runtime-unity-tutorial/

using Unity.IO.LowLevel.Unsafe;
using UnityEngine;

public class Test_Physics3D : MonoBehaviour
{
    public GameObject[] prefabs;

    string[] files = { "fire", "fire3", "head", "spider", "spot", "temp_image" };


    public float scaleMul = 1;

    Collider coll;

    private float timer = 0;

    void Start()
    {
        coll = GameObject.Find("ground1/Plane-col").GetComponent<Collider>();
    }

    public GameObject CreateObj(float x, float y, float z)
    {
        var pos = new Vector3(x, y, z);

        var rnd = Random.Range(0, prefabs.Length);

        var g = Instantiate(prefabs[rnd], pos, prefabs[rnd].transform.rotation);

        g.transform.localScale = new Vector3(g.transform.localScale.x * scaleMul,
            g.transform.localScale.y * scaleMul,
            g.transform.localScale.z * scaleMul);


        Color color = new Color(Random.Range(0f, 1), Random.Range(0f, 1), Random.Range(0f, 1));
        //Material.Set(g, color, null);

        string fn = files[Random.Range(0, files.Length)];
        //Material.Set(g, null, fn);

        Material.Set(g, color, fn);


        return g;
    }

    void Update()
    {
        timer += Time.deltaTime;
        if (timer > 0.1)
        {
            timer = 0;

            float S = 5;
            float x = Random.Range(-S, S);
            float z = Random.Range(-S, S);
            float y = 3;
            CreateObj(x, y, z);

        }
    }

    /*
        public void RandomMaterial(GameObject g)
        {
            if (g.transform.childCount == 0) return;
            MeshRenderer m;
            if (g.transform.GetChild(0).TryGetComponent<MeshRenderer>(out m))
            {
                for (int q = 0; q < m.materials.Length; q++)
                {
                    m.materials[q].color = new Color(Random.Range(0f, 1), Random.Range(0f, 1), Random.Range(0f, 1));

                    string f = files[Random.Range(0,files.Length)];
                    Texture tex = Resources.Load<Texture>(f);
                    m.materials[q].mainTexture = tex;
                }
            }
        }*/

}
