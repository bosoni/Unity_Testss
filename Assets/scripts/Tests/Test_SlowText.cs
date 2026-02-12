using UnityEngine;
using UnityEngine.UI;

public class Test_SlowText : MonoBehaviour
{
    string txt = "Unity 6 test...\nBlah blah blah\n\n....\n...\n..\n.\nHello there!\n\n-\n--\n---\n----\n-----\n----\n---\n--\n-\n\n.";
    float pos = 0;

    void Update()
    {
        pos += Time.deltaTime * 10;
        if (pos >= txt.Length)
            pos = 0;

        GetComponent<Text>().text = txt.Substring(0, (int)pos);
    }

    public void SetText(string newText)
    {
        txt = newText;
        pos = 0;
    }

}
