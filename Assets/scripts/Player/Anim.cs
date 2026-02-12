using UnityEngine;


public class Anim : MonoBehaviour
{
    public Animator animator;

    void Start()
    {
        if (!animator)
            animator = GetComponent<Animator>();
    }

    public void SetAnim(string name, bool enable)
    {
        animator?.SetBool(name, enable);
    }

}
