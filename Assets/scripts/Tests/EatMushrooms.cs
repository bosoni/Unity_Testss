using UnityEngine;
using UnityEngine.InputSystem;

public class EatMushrooms : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        Singleton.instance.movingMode = Singleton.MovingMode.Forward;
    }

    void OnControllerColliderHit(ControllerColliderHit hit)
    {
        //Debug.Log("OnControllerColliderHit: "+hit.gameObject.name);

        if (hit.gameObject.name.Contains("mushroom"))
        {
            var stxt = GameObject.Find("UI/ScoreText").GetComponent<ScoreText>();
            stxt.score++;
            Destroy(hit.gameObject);

            // left & right  motors (0.0 - 1.0))
            Gamepad.current?.SetMotorSpeeds(0.75f, 0.65f);

            return;
        }
    }
}
