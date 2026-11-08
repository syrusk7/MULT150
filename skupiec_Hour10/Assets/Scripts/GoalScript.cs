using UnityEngine;

public class GoalScript : MonoBehaviour
{
    public bool isSolved = false;
    public int ballAmount = 1;
    void OnTriggerEnter(Collider collider)
    {
        GameObject collidedWith = collider.gameObject;
        if(collidedWith.tag == gameObject.tag)
        {
            Destroy (collidedWith);
            ballAmount -= 1;
            if (ballAmount <= 0)
            {
                isSolved = true;
                GetComponent<Light>().enabled = false;
            }
        }
    }
}
