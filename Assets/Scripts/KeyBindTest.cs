using UnityEngine;
using UnityEngine.InputSystem;

public class KeyBindTest : MonoBehaviour
{
    public InputActionAsset axonsPlayerAction;
    public Animator axonsAnimator;


    // Update is called once per frame
    void Update()
    {
        if (axonsPlayerAction.FindAction("Move").IsPressed())
        {
             axonsAnimator.SetBool("Walk", true);
        }
        else axonsAnimator.SetBool("Walk", false);
        
        if (axonsPlayerAction.FindAction("Jump").IsPressed())
        {
            axonsAnimator.SetBool("Jump", true);
        }
        else axonsAnimator.SetBool("Jump", false);
    }
    
}