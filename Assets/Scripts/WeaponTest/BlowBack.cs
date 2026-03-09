using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BlowBack : MonoBehaviour
{
    public float recoilAmount = -10f;

    private float MaxSliderPos = 0f;
    public float MinSliderPos;

    private float ReturnPos = 0f;
    private float recoilRecoverTime = 0.25f;
    private float currentRecoilZPos;
    private float currentRecoilZPosV;

    public GameObject Slider;
    public GameObject Shell;
    public GameObject ShellEjectPoint;

    public float slowdownFactor = 0.05f;
    public float slowdownLength = 2f;

    public void Update()
    {
        //if (Input.GetButton("Fire2"))
        //{
        //    Time.timeScale = slowdownFactor;
        //    Time.fixedDeltaTime = Time.timeScale* .02f;
        //}

        /*
        Time.timeScale += (1f / slowdownLength) * Time.unscaledDeltaTime;
        Time.timeScale = Mathf.Clamp(Time.timeScale, 0f, 1f);
        */
        
        //if (Input.GetButton("Fire1")/* && Slider.transform.localPosition.z < -0.1*/)
        //{
            /*if (Time.time - lastfired > 1 / FireRate)
            {*/
            //BlowBackFunction();
            //}
        //}
        

        //if (Input.GetButtonDown("Fire1") && transform.position.x > -0.)
        //{
        //    currentRecoilZPos -= recoilAmount;
        //}

        //Debug.Log(currentRecoilZPos);

        currentRecoilZPos = Mathf.SmoothDamp(currentRecoilZPos, ReturnPos, ref currentRecoilZPosV, recoilRecoverTime);

        currentRecoilZPos = Mathf.Clamp(currentRecoilZPos, -0.15f, 0f);
        Slider.transform.localPosition = new Vector3(currentRecoilZPos, Slider.transform.localPosition.y, Slider.transform.localPosition.z);
    }

    public void BlowBackFunction()
    {
        currentRecoilZPos = -recoilAmount;
        Instantiate(Shell, ShellEjectPoint.transform.position, Quaternion.identity);
        //StartCoroutine(BlowBackFunc());
    }

    //public IEnumerator BlowBackFunc()
    //{
    //    currentRecoilZPos = recoilAmount;
    //    yield return new WaitForSecondsRealtime(0);
    //}
}

