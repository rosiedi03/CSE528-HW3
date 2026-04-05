using UnityEngine;

public class EnemyMove : MonoBehaviour
{
    public Transform player;
    public float speed = 2f;

    void Update()
    {
        if (player != null)
        {
            Vector3 direction = player.position - transform.position;
            direction.y = 0;

            transform.rotation = Quaternion.LookRotation(direction);
            transform.position += direction.normalized * speed * Time.deltaTime;
        }
    }
}