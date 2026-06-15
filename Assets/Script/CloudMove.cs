using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CloudMove : MonoBehaviour
{
    public float speed = 20f;
    public float resetPositionX = -1200f;
    public float endPosition = 1200f;
    void Update()
    {
        transform.Translate(Vector3.right * speed * Time.deltaTime);
        if (transform.localPosition.x > endPosition)
        {
            transform.localPosition = new Vector3(resetPositionX, transform.localPosition.y, transform.localPosition.z);
        }
    }
}
