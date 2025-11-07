using System;
using UnityEngine;

public class LoaderCallback : MonoBehaviour
{ 
    private bool isFirstUpdate = true;


    private void Update()
    {
        if (isFirstUpdate)
        {
            isFirstUpdate = false;
            Loader.LoaderCallback(); // On the first frame that this script is enabled, we call the loader callback.
            // Which will load the target Scene set in the first place.
        }
    }
}
