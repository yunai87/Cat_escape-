using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using UnityEditor.Experimental.GraphView;
using System.Numerics;
public class ArrowController : MonoBehaviour
{
    GameObject player_0;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        this.player_0 = GameObject.Find("player_0");
    }

    // Update is called once per frame
    void Update()
    {
        transform.Translate(0, -0.1f, 0);
        if (transform.position.y < -5.0f)
        {
            Destroy(gameObject);
        }

        UnityEngine.Vector2 p1 = transform.position;
        UnityEngine.Vector2 p2 = this.player_0.transform.position;
        UnityEngine.Vector2 dir = p1 - p2;
        float d = dir.magnitude;
        float r1 = 0.5f;
        float r2 = 1.0f;
        if (d<r1+r2)
        {
            GameDirector director = GameObject.Find("GameDirector").GetComponent<GameDirector>();
            director.GetComponent< GameDirector >().DecreaseHpGauge();
            Destroy(gameObject);
        }
    }
}
