using System;
using System.Collections;
using UnityEngine;


public class Cube : Singleton<Cube>
{
    // -------------------------------------------------------------------------
    // Public Delegates and Events:
    // ----------------------------
    //   OnCubeDestroyed
    // -------------------------------------------------------------------------

    #region .  Public Delegates and Events  .

    //public delegate void  onCubeDestroyed();
    //public static   event onCubeDestroyed OnCubeDestroyed;

    public static   event Action<Cube> OnCubeDestroyed = delegate { };

    //public static event Action<Brick> OnBrickDestroyed = delegate { };

    #endregion


    // --------------------------------------------------------------
    // Public Properties:
    // ------------------
    //   cubesPerAxis
    //   alphaValue
    //   delay
    //   fadeDelay
    //   force
    //   radius
    // --------------------------------------------------------------

    #region .  Public Properties  .

    public int   cubesPerAxis;
    public float alphaValue   =   0.0f;
    public float delay        =   1.0f;
    public float fadeDelay    =  10.0f;
    public float force        = 300.0f;
    public float radius       =   2.0f;

    #endregion


    // --------------------------------------------------------------
    // Private Properties:
    // -------------------
    //   _localScaleDiv2
    //   _material
    // --------------------------------------------------------------

    #region .  Private Properties  .

    private Vector3  _localScaleDiv2;
    private Material _material;

    #endregion


    // -------------------------------------------------------------------------
    // Private Methods:
    // ----------------
    //   Awake()
    //   CreateCube()
    //   ExplodeCube()
    //   OnMouseDown()
    //   FadeToDestroy()
    //   OnMouseUp()
    //   Start()
    //   Update()
    // -------------------------------------------------------------------------

    #region .  Awake()  .
    // -------------------------------------------------------------------------
    //  Method.......:  Awake()
    //  Description..:  Start is called before the first frame update.
    //  Parameters...:  None
    //  Returns......:  Nothing
    // -------------------------------------------------------------------------

    private void Awake()
    {

    }   // Awake()
    #endregion


    #region .  CreateCube()  .
    // -------------------------------------------------------------------------
    //  Method.......:  CreateCube()
    //  Description..:  
    //  Parameters...:  None
    //  Returns......:  GameObject - cube
    // -------------------------------------------------------------------------
    private GameObject CreateCube(Vector3 coordinates)
    {
        GameObject cube     = GameObject.CreatePrimitive(PrimitiveType.Cube);
        Vector3   firstCube = gameObject.transform.position - this._localScaleDiv2 + (cube.transform.localScale / 2);

        cube.transform.localScale = gameObject.transform.localScale / this.cubesPerAxis;
        cube.transform.position   = firstCube + Vector3.Scale(coordinates, cube.transform.localScale);
        cube.GetComponent<Renderer>().material = this._material;

        //StartCoroutine(Utils.Instance.SetMaterial(cube, 0.0f, this._material));

        Rigidbody rb = cube.AddComponent<Rigidbody>();
        rb.AddExplosionForce(force, gameObject.transform.position, radius);

        return cube;

    }   // CreateCube()
    #endregion


    #region .  ExplodeCube()  .
    // -------------------------------------------------------------------------
    //  Method.......:  ExplodeCube()()
    //  Description..:  
    //  Parameters...:  None
    //  Returns......:  Nothing
    // -------------------------------------------------------------------------
    private void ExplodeCube()
    {
        GameObject cube;

        //SoundManager.Instance.PlaySound("Explosion_1");

        Debug.Log($"Cube.ExplodeCube:  {this.name}");

        for (int x = 0; x < this.cubesPerAxis; x++)
        {
            for (int y = 0; y < this.cubesPerAxis; y++)
            {
                for (int z = 0; z < this.cubesPerAxis; z++)
                {
                    cube = CreateCube(new Vector3(x, y, z));

                    Utils.Instance.FadeOut(cube, 3.0f);

                    ////Destroy(cube, UnityEngine.Random.Range(0.5f, 3.0f));
                    //StartCoroutine(FadeToDestroy(cube, alphaValue, fadeDelay));
                }
            }
        }

        Destroy(gameObject);

        OnCubeDestroyed(this);

    }   // ExplodeCube()
    #endregion


    #region .  FadeToDestroy()  .
    // -------------------------------------------------------------------------
    //  Method.......:  FadeToDestroy()
    //  Description..:  
    //  Parameters...:  None
    //  Returns......:  Nothing
    // -------------------------------------------------------------------------
    private IEnumerator FadeToDestroy(GameObject cube, float alphaValue, float fadeDelay)
    {
        Renderer render = cube.GetComponent<Renderer>();

        float alpha = render.material.color.a;

        for (float t = 0.0f; t < 1.0f; t += Time.deltaTime / fadeDelay)
        {
            Color color = new Color(render.material.color.r, render.material.color.g, render.material.color.b, Mathf.Lerp(alpha, alphaValue, t));
            render.material.color = color;
            yield return null;
        }

        Destroy(cube);

    }   // FadeTo()
    #endregion


    #region .  OnMouseDown()  .
    // -------------------------------------------------------------------------
    //  Method.......:  OnMouseDown()
    //  Description..:  
    //  Parameters...:  None
    //  Returns......:  Nothing
    // -------------------------------------------------------------------------
    private void OnMouseDown()
    {
        Debug.Log($"Cube.OnMouseDown:  {gameObject.name} clicked.");
        UIManager.Instance.UpdateCubeNameValue(gameObject);

    }   // OnMouseDown()
    #endregion


    #region .  OnMouseUp()  .
    // -------------------------------------------------------------------------
    //  Method.......:  OnMouseUp()
    //  Description..:  
    //  Parameters...:  None
    //  Returns......:  Nothing
    // -------------------------------------------------------------------------
    private void OnMouseUp()
    {
        Debug.Log($"Cube.OnMouseUp:  Mouse Up");
        this.ExplodeCube();

    }   // OnMouseUp()
    #endregion


    #region .  Start()  .
    // -------------------------------------------------------------------------
    //  Method.......:  Start()
    //  Description..:  Start is called before the first frame update.
    //  Parameters...:  None
    //  Returns......:  Nothing
    // -------------------------------------------------------------------------

    private void Start()
    {
        this.cubesPerAxis    = GameManager.Instance.cubesPerAxis;

        this._localScaleDiv2 = gameObject.transform.localScale / 2f;
        this._material       = this.gameObject.GetComponent<Renderer>().material;

        Debug.Log($"Cube.Start() - this._material:  {this._material}");

    }   // Start()
    #endregion


}   // class Cube
