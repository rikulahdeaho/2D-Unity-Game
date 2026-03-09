using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering.PostProcessing;
using UnityEngine.UI;

public class PostPOptionsM : MonoBehaviour
{
    public GameObject MainCamera;
    public Text PostPText;

    private int LastPostPState;
    private bool toggle = true;
    private PostProcessLayer PostPLayer;

    public void Start()
    {
        PostPLayer = MainCamera.GetComponent<PostProcessLayer>();
        LastPostPState = PlayerPrefs.GetInt("PostPState");
        if(LastPostPState == 1)
        {
            toggle = true;
            PostPText.text = "ENABLED";
        }
        else
        {
            toggle = false;
            PostPText.text = "DISABLED";
        }
    }

    public void changePostPState()
    {
        if (!toggle)
        {
            PostPLayer.enabled = !PostPLayer.enabled;
            PlayerPrefs.SetInt("PostPState", 1);
            PostPText.text = "ENABLED";
            toggle = true;
        }
        else
        {
            PostPLayer.enabled = !PostPLayer.enabled;
            PlayerPrefs.SetInt("PostPState", 0);
            PostPText.text = "DISABLED";
            toggle = false;
        }
    }
}
