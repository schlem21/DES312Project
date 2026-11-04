using UnityEngine;

public class EnemyFollow : MonoBehaviour
{


    public float speed;

    Transform followplayer;


    void Start()
    {
        followplayer = GameObject.FindGameObjectWithTag("Player").GetComponent<Transform>();

    }

    void Update()
    {


        transform.position = Vector2.MoveTowards(transform.position, followplayer.position, speed * Time.deltaTime);


        //credit for this script goes to Blackthornprod on Youtube ^

    }
}
