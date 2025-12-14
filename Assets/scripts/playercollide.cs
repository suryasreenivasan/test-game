using UnityEngine;
using UnityEngine.UIElements;

public class playercollide : MonoBehaviour
{
	public PlayerMovement movement;

   void OnCollisionEnter (Collision collisionInfo)
	{
		if (collisionInfo.collider.tag == "obstacle")
		{
			Debug.Log("obstacle has been hit");
			movement.enabled = false;
            FindObjectOfType<GameManager>().EndGame();

        }
        if (collisionInfo.collider.tag == "movingobstacle")
		{
			Debug.Log("moving obstacle has been hit");
			movement.enabled = false;
			FindObjectOfType<GameManager>().EndGame();

		}
	}
}
