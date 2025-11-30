using System.Collections;
using UnityEngine;
using UnityEngine.UI;


public class Utils : Singleton<Utils>
{
    // -------------------------------------------------------------------------
    // Public Methods:
    // ---------------
    //   FadeIn()
    //   FadeOut()
    //   SetMaterial()
    // -------------------------------------------------------------------------

    #region .  FadeIn()  .
    // -------------------------------------------------------------------------
    //   Method.......:  FadeIn()
    //   Description..:  
    //   Parameters...:  None
    //   Returns......:  Nothing
    // -------------------------------------------------------------------------
    public void FadeIn(GameObject objectToFade, float duration)
    {
        // Fade out in duration seconds.
        StartCoroutine(fadeInAndOut(objectToFade, true, duration));

    }   // FadeIn()
    #endregion


    #region .  FadeOut()  .
    // -------------------------------------------------------------------------
    //   Method.......:  FadeOut()
    //   Description..:  
    //   Parameters...:  None
    //   Returns......:  Nothing
    // -------------------------------------------------------------------------
    public void FadeOut(GameObject objectToFade, float duration)
    {
        // Fade out in duration seconds.
        StartCoroutine(fadeInAndOut(objectToFade, false, duration));

    }   // FadeOut()
    #endregion


    #region .  SetMaterial()  .
    // -------------------------------------------------------------------------
    //   Method.......:  SetMaterial()
    //   Description..:  
    //   Parameters...:  None
    //   Returns......:  Nothing
    // -------------------------------------------------------------------------
    public IEnumerator SetMaterial(GameObject gameObject, float delay, Material material)
    {
        yield return new WaitForSeconds(delay);

        gameObject.GetComponent<Renderer>().material = material;


    }   // SetMaterial()
    #endregion


    // -------------------------------------------------------------------------
    // Private Methods:
    // ----------------
    //   fadeInAndOut()
    // -------------------------------------------------------------------------

    #region .  fadeInAndOut()  .
    // -------------------------------------------------------------------------
    //   Method.......:  fadeInAndOut()
    //   Description..:  
    //   Parameters...:  None
    //   Returns......:  Nothing
    // -------------------------------------------------------------------------
    private IEnumerator fadeInAndOut(GameObject objectToFade, bool fadeIn, float duration)
    {
        float counter = 0f;

        //Set Values depending on if fadeIn or fadeOut
		float a = (fadeIn) ? 0 : 1;
		float b = (fadeIn) ? 1 : 0;

        //float a;
		//float b;
        //if (fadeIn)
        //{
        //    a = 0;
        //    b = 1;
        //}
        //else
        //{
        //    a = 1;
        //    b = 0;
        //}

        int mode = 0;
        Color currentColor = Color.clear;

        SpriteRenderer tempSPRenderer = objectToFade.GetComponent<SpriteRenderer>();
        Image          tempImage      = objectToFade.GetComponent<Image>();
        RawImage       tempRawImage   = objectToFade.GetComponent<RawImage>();
        MeshRenderer   tempRenderer   = objectToFade.GetComponent<MeshRenderer>();
        Text           tempText       = objectToFade.GetComponent<Text>();

        //Check if this is a Sprite
        if (tempSPRenderer != null)
        {
            mode         = 0;
            currentColor = tempSPRenderer.color;
        }
        //Check if Image
        else if (tempImage != null)
        {
            mode         = 1;
            currentColor = tempImage.color;
        }
        //Check if RawImage
        else if (tempRawImage != null)
        {
            mode         = 2;
            currentColor = tempRawImage.color;
        }
        //Check if Text 
        else if (tempText != null)
        {
            mode         = 3;
            currentColor = tempText.color;
        }

        //Check if 3D Object
        else if (tempRenderer != null)
        {
            mode = 4;
            currentColor = tempRenderer.material.color;

            //ENABLE FADE Mode on the material if not done already
            tempRenderer.material.SetFloat("_Mode", 2);
            tempRenderer.material.SetInt("_SrcBlend", (int)UnityEngine.Rendering.BlendMode.SrcAlpha);
            tempRenderer.material.SetInt("_DstBlend", (int)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
            tempRenderer.material.SetInt("_ZWrite", 0);
            tempRenderer.material.DisableKeyword("_ALPHATEST_ON");
            tempRenderer.material.EnableKeyword("_ALPHABLEND_ON");
            tempRenderer.material.DisableKeyword("_ALPHAPREMULTIPLY_ON");
            tempRenderer.material.renderQueue = 3000;
        }
        else
        {
            yield break;
        }

        while (counter < duration)
        {
            counter += Time.deltaTime;
            float alpha = Mathf.Lerp(a, b, counter / duration);

            switch (mode)
            {
                case 0:
                    tempSPRenderer.color        = new Color(currentColor.r, currentColor.g, currentColor.b, alpha);
                    break;

                case 1:
                    tempImage.color             = new Color(currentColor.r, currentColor.g, currentColor.b, alpha);
                    break;

                case 2:
                    tempRawImage.color          = new Color(currentColor.r, currentColor.g, currentColor.b, alpha);
                    break;

                case 3:
                    tempText.color              = new Color(currentColor.r, currentColor.g, currentColor.b, alpha);
                    break;

                case 4:
                    tempRenderer.material.color = new Color(currentColor.r, currentColor.g, currentColor.b, alpha);
                    break;
            }

            yield return null;
        }

    }   // fadeInAndOut()
    #endregion


}   // class Utils
