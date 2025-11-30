using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;


public class GameManager : Singleton<GameManager>
{
    // --------------------------------------------------------------
    // Public Properties:
    // ------------------
    //   cubesPerAxis
    //   delay
    //   cubePrefab
    //   floor
    //   mainCamera
    //   materials
    // --------------------------------------------------------------

    #region .  Public Properties  .

    [Range(1, 10)]
    public int        cubesPerAxis = 4;
    public float      delay       = 1f;

    public GameObject cubePrefab;
    public GameObject floor;
    public Camera     mainCamera;
    public Material[] materials;

    #endregion


    // -------------------------------------------------------------------------
    // Public Methods:
    // ---------------
    //   OnPointerClick()
    // -------------------------------------------------------------------------

    #region .  OnPointerClick() - sound  .
    // -------------------------------------------------------------------------
    //   Method.......:  OnPointerClick()
    //   Description..:  
    //   Parameters...:  None
    //   Returns......:  Nothing
    // -------------------------------------------------------------------------
    public void OnPointerClick(PointerEventData pointerEventData)
    {
        Debug.Log($"DeastoyOnClick.OnPointerClick:  pointerEventData: {pointerEventData}");
        Debug.Log($"DeastoyOnClick.OnPointerClick:  gameObject: {this.gameObject}");

        Destroy(gameObject);

    }   // OnPointerClick()
    #endregion


    // --------------------------------------------------------------
    // Private Properties:
    // -------------------
    //   _cubes;
    //   _initialCameraTransform
    //   _initialFloorTransform
    //   _localScaleDiv2
    //   _material
    //   _numberOfCubes
    //   _numberOfCubesRemaning
    // --------------------------------------------------------------

    #region .  Private Properties  .

    private List<GameObject> _cubes;
    private Transform        _initialCameraTransform;
    private Transform        _initialFloorTransform;
    private Vector3          _localScaleDiv2;
    private Material         _material;
    private int              _numberOfCubes = 0; 
    private int              _numberOfCubesRemaning;

    #endregion


    // -------------------------------------------------------------------------
    // Private Methods:
    // ----------------
    //   ResetPosition()
    //   Restart()
    // -------------------------------------------------------------------------

    #region .  ResetPosition()  .
    // -------------------------------------------------------------------------
    //  Method.......:  ResetPosition()
    //  Description..:  
    //  Parameters...:  None
    //  Returns......:  Nothing
    // -------------------------------------------------------------------------
    public void ResetPosition()
    {
        this.mainCamera.transform.position = this._initialCameraTransform.position;
        this.mainCamera.transform.rotation = this._initialCameraTransform.rotation;

        this.floor .transform.position     = this._initialFloorTransform .position;
        this.floor .transform.rotation     = this._initialFloorTransform .rotation;

        UIManager.Instance.UpdateFloorPositionValue(this.floor.transform);
        UIManager.Instance.UpdateFloorRotationValue(this.floor.transform);

    }   // ResetPosition()
    #endregion


    #region .  Restart()  .
    // -------------------------------------------------------------------------
    //  Method.......:  Restart()
    //  Description..:  
    //  Parameters...:  None
    //  Returns......:  Nothing
    // -------------------------------------------------------------------------
    public void Restart()
    {
        this.DestroyAllCubes();

        this.AddCubes();

        UIManager.Instance.UpdateCountValue(this._numberOfCubes);
        UIManager.Instance.UpdateCountRemainingValue(this._numberOfCubesRemaning);
        UIManager.Instance.UpdateCubeNameValue(null);

    }   // Restart()
    #endregion


    // -------------------------------------------------------------------------
    // Private Methods:
    // ----------------
    //   AddCubes()
    //   DestroyAllCubes()
    //   OnCubeDestroyed()
    //   OnDisable()
    //   OnEnable()
    //   OnMouseDown()
    //   OnMouseUp()
    //   Start()
    //   Update()  --  COMMENTED OUT
    // -------------------------------------------------------------------------

    #region .  AddCubes()  .
    // -------------------------------------------------------------------------
    //  Method.......:  AddCubes()
    //  Description..:  
    //  Parameters...:  None
    //  Returns......:  Nothing
    // -------------------------------------------------------------------------
    private void AddCubes()
    {
        this._cubes = new List<GameObject>();

        int count = 0;

        for (float z = -9.5f; z <= 9.5f; z++)
        {
            for (float y = 0.5f; y < 9.5f; y++)
            {
                for (float x = -9.5f; x <= 9.5f; x++)
                {

                    GameObject cube = Instantiate(cubePrefab, new Vector3(x, y, z), Quaternion.identity);
                    cube.name = $"Cube-{++count}";
                    //cube.tag  = "Cube";
                    cube.GetComponent<Renderer>().material = materials[Random.Range(0, materials.Length - 1)];

                    this._cubes.Add(cube);

                    //StartCoroutine(Utils.Instance.SetMaterial(cube, 0.0f, materials[Random.Range(0, materials.Length - 1)]));
                }
            }
        }

        this._numberOfCubes         = count;
        this._numberOfCubesRemaning = count;

    }   // AddCubes()
    #endregion


    #region .  DestroyAllCubes()  .
    // -------------------------------------------------------------------------
    //  Method.......:  DestroyAllCubes()
    //  Description..:  
    //  Parameters...:  None
    //  Returns......:  Nothing
    // -------------------------------------------------------------------------
    private void DestroyAllCubes()
    {
        if (this._cubes != null)
        {
            foreach (GameObject cube in this._cubes)
            {
                Destroy(cube);
            }
        }

    }   // DestroyAllCubes()
    #endregion


    #region .  OnCubeDestroyed()  .
    // -------------------------------------------------------------------------
    //   Method.......:  OnCubeDestroyed()
    //   Description..:  
    //   Parameters...:  None
    //   Returns......:  Nothing
    // -------------------------------------------------------------------------
    private void OnCubeDestroyed(Cube cube)
    {
        SoundManager.Instance.PlaySound("Explosion_1");

        this._numberOfCubesRemaning--;
        UIManager.Instance.UpdateCountRemainingValue(this._numberOfCubesRemaning);

    }   // OnCubeDestroyed()
    #endregion


    #region .  OnDisable()  .
    // -------------------------------------------------------------------------
    //   Method.......:  OnDisable()
    //   Description..:  
    //   Parameters...:  None
    //   Returns......:  Nothing
    // -------------------------------------------------------------------------
    private void OnDisable()
    {
        Cube.OnCubeDestroyed -= this.OnCubeDestroyed;

    }   // OnDisable()
    #endregion


    #region .  OnEnable()  .
    // -------------------------------------------------------------------------
    //   Method.......:  OnEnable()
    //   Description..:  
    //   Parameters...:  None
    //   Returns......:  Nothing
    // -------------------------------------------------------------------------
    private void OnEnable()
    {
        Cube.OnCubeDestroyed += this.OnCubeDestroyed;

    }   // OnEnable()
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
        Debug.Log($"GameManager.OnMouseDown:  Cube clicked.");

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
        Debug.Log($"GameManager.OnMouseUp:  Mouse Up");

    }   // OnMouseUp()
    #endregion


    #region .  Start()  .
    // -------------------------------------------------------------------------
    //  Method.......:  Start()
    //  Description..:  Start is called before the first frame update.
    //  Parameters...:  None
    //  Returns......:  Nothing
    // --------------------------------------------------------------e-----------
    private void Start()
    {
        this._initialFloorTransform  = this.floor     .transform;
        this._initialCameraTransform = this.mainCamera.transform;
        this._localScaleDiv2         = this.gameObject.transform.localScale / 2f;
        this._material               = this.cubePrefab.GetComponent<Renderer>().sharedMaterial;

        this.Restart();

    }   // Start()
    #endregion


    #region .  Update()  --  COMMENTED OUT  .
    // -------------------------------------------------------------------------
    //  Method.......:  CreateCube()
    //  Description..:  
    //  Parameters...:  None
    //  Returns......:  Nothing
    // -------------------------------------------------------------------------
    private void Update()
    {
        //if (Input.GetMouseButtonDown(0))
        //{
        //    Invoke("ExplodeCube", delay);
        //}

    }   // Update()
    #endregion


}   // class GameManager
