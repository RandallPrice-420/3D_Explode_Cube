using UnityEngine;


public class CameraController : MonoBehaviour
{
    // --------------------------------------------------------------
    // Public Properties:
    // ------------------
    //   moveSpeed
    //   rotateSpeed
    // --------------------------------------------------------------

    #region .  Private Properties  .

    public float moveSpeed   = 10.0f;
    public float rotateSpeed = 20.0f;

    #endregion


    // -------------------------------------------------------------------------
    // Private Methods:
    // ----------------
    //   Start()
    //   Update()
    // -------------------------------------------------------------------------

    #region .  Start()  .
    // -------------------------------------------------------------------------
    //  Method.......:  Start()
    //  Description..:  Start is called before the first frame update.
    //  Parameters...:  None
    //  Returns......:  Nothing
    // -------------------------------------------------------------------------
    private void Start()
    {
        //Cursor.lockState = CursorLockMode.Locked;

    }   // Start()
    #endregion


    #region .  Update()  .
    // -------------------------------------------------------------------------
    //  Method.......:  CreateCube()
    //  Description..:  
    //  Parameters...:  None
    //  Returns......:  Nothing
    // -------------------------------------------------------------------------
    private void Update()
    {
        bool didCameraMove = false;


        // Key A or Key D
        if (Input.GetKey(KeyCode.A)      || Input.GetKey(KeyCode.LeftArrow))
        {
            this.transform.position += Time.deltaTime * this.moveSpeed * this.transform.right;         // LEFT     -   A, LEFT ARROW
            didCameraMove = true;
        }
        else if (Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.RightArrow))
        {
            this.transform.position -= Time.deltaTime * this.moveSpeed * this.transform.right;         // RIGHT    -   D, RIGHT ARROW
            didCameraMove = true;
        }

        // Key S or W
        if (Input.GetKey(KeyCode.S)      || Input.GetKey(KeyCode.Keypad8))
        {
            this.transform.position += Time.deltaTime * this.moveSpeed * this.transform.forward;       // BACKWARD -   S, KEYPAD 8
            didCameraMove = true;
        }
        else if (Input.GetKey(KeyCode.W) || Input.GetKey(KeyCode.Keypad2))
        {
            this.transform.position -= Time.deltaTime * this.moveSpeed * this.transform.forward;       // FORWARD  -   W, KEYPAD 2
            didCameraMove = true;
        }

        // Key Q or E
        if (Input.GetKey(KeyCode.Q)      || Input.GetKey(KeyCode.DownArrow))
        {
            this.transform.position -= Time.deltaTime * this.moveSpeed * this.transform.up;            // DOWN     -   Q, DOWN ARROW
            didCameraMove = true;
        }
        else if (Input.GetKey(KeyCode.E) || Input.GetKey(KeyCode.UpArrow))
        {
            this.transform.position += Time.deltaTime * this.moveSpeed * this.transform.up;            // UP       -   E, UP ARROW
            didCameraMove = true;
        }

        // Left Mouse Button
        if (Input.GetMouseButton(1))                                                                   // ROTATE
        {
            float x = Time.deltaTime * this.rotateSpeed * Input.GetAxis("Mouse X");
            float y = Time.deltaTime * this.rotateSpeed * Input.GetAxis("Mouse Y");

            x = Mathf.Clamp(x, -10f, 10f);
            y = Mathf.Clamp(y, -10f, 10f);

            this.transform.Rotate(0f,  x, 0f, Space.World);
            this.transform.Rotate(-y, 0f, 0f, Space.World);

            didCameraMove = true;
        }

        if (didCameraMove)
        {
            UIManager.Instance.UpdateCameraPositionValue(this.transform);
            UIManager.Instance.UpdateCameraRotationValue(this.transform);
        }

    }   // Update()
    #endregion


}  // class CameraController
