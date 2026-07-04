using UnityEngine;

public class MovingBlock : MonoBehaviour
{
    public float speed = 5f;
    public int movingX = 1;
    void Start()
    {

    }

    void Update()
    {
        if (movingX  == 1) {
            transform.Translate(Vector3.right * speed * Time.deltaTime);
        }
        else {
            transform.Translate(Vector3.forward * speed * Time.deltaTime);
        }
        if(Mathf.Abs(transform.position.x)>10||Mathf.Abs(transform.position.z)>10) {
            speed*=-1;
        }
    }
}
 