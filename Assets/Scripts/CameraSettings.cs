using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering.PostProcessing;

public class CameraSettings : MonoBehaviour
{
    private PostProcessLayer PostPLayer;
    private int PostPState;

    void Start()
    {
        PostPLayer = this.gameObject.GetComponent<PostProcessLayer>();
        PostPState = PlayerPrefs.GetInt("PostPState");
        if (PostPState == 1)
        {
            PostPLayer.enabled = true;
        }
        else
        {
            PostPLayer.enabled = false;
        }
    }
}
