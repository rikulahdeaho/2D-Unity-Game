using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FadeOut : MonoBehaviour
{
    public float minimum = 0.0f;
    public float maximum = 1f;
    private float speed = 3.5f;
    public float threshold = float.Epsilon;
    public bool faded = false;
    public SpriteRenderer sprite;

    void Update()
    {
        if (!faded)
        {
            float step = speed * Time.deltaTime;
            sprite.color = new Color(250, 0, 0, Mathf.Lerp(sprite.color.a, minimum, step));
            if (Mathf.Abs(sprite.color.a - minimum) <= threshold)
                faded = true;
        }
    }
}
