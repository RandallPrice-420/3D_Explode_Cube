using System;
using TMPro;
using UnityEngine;


public class UIManager : Singleton<UIManager>
{
    // -------------------------------------------------------------------------
    // Public Delegates and Events:
    // ----------------------------
    //   OnObjectClicked
    // -------------------------------------------------------------------------

    #region .  Public Delegates and Events  .

    public delegate void onObjectClicked();
    public static   event Action<GameObject> OnObjectClicked;

    #endregion


    // -------------------------------------------------------------------------
    // Public Properties:
    // ------------------
    //   TextCameraPositionValue
    //   TextCameraRotationValue
    //   TextCountRemainingValue
    //   TextCountValue
    //   TextCubeNameValue
    //   TextFloorPositionValue
    //   TextFloorRotationValue
    // -------------------------------------------------------------------------

    #region .  Public Properties  .

    public TMP_Text TextCameraPositionValue;
    public TMP_Text TextCameraRotationValue;
    public TMP_Text TextCountRemainingValue;
    public TMP_Text TextCountValue;
    public TMP_Text TextCubeNameValue;
    public TMP_Text TextFloorPositionValue;
    public TMP_Text TextFloorRotationValue;

    #endregion


    // -------------------------------------------------------------------------
    // Public Methods:
    // ---------------
    //   UpdateCameraPositionValue()
    //   UpdateCameraRotationValue()
    //   UpdateCountValue()
    //   UpdateCountRemainingValue()
    //   UpdateCubeNameValue()
    //   UpdateFloorPositionValue()
    //   UpdateFloorRotationValue()
    // -------------------------------------------------------------------------

    #region .  UpdateCameraPositionValue()  .
    // -------------------------------------------------------------------------
    //   Method.......:  UpdateCameraPositionValue()
    //   Description..:  
    //   Parameters...:  None
    //   Returns......:  Nothing
    // -------------------------------------------------------------------------
    public void UpdateCameraPositionValue(Transform transform)
    {
        TextCameraPositionValue.text = transform.position.ToString();

    }   // UpdateCameraPositionValue
    #endregion


    #region .  UpdateCameraRotationValue()  .
    // --------------------------------------------------------------------
    //   Method.......:  UpdateCameraRotationValue()
    //   Description..:  
    //   Parameters...:  None
    //   Returns......:  Nothing
    // -------------------------------------------------------------------------
    public void UpdateCameraRotationValue(Transform transform)
    {
        TextCameraRotationValue.text = transform.rotation.ToString();

    }   // UpdateFloorRotationValue
    #endregion


    #region .  UpdateCountRemainingValue()  .
    // -------------------------------------------------------------------------
    //   Method.......:  UpdaUpdateCountRemainingValueteCubesValue()
    //   Description..:  
    //   Parameters...:  None
    //   Returns......:  Nothing
    // -------------------------------------------------------------------------
    public void UpdateCountRemainingValue(int value)
    {
        TextCountRemainingValue.text = value.ToString();

    }   // UpdateCountRemainingValue()

    #endregion


    #region .  UpdateCountValue()  .
    // -------------------------------------------------------------------------
    //   Method.......:  UpdateCountValue()
    //   Description..:  
    //   Parameters...:  None
    //   Returns......:  Nothing
    // -------------------------------------------------------------------------
    public void UpdateCountValue(int value)
    {
        TextCountValue.text = value.ToString();

    }   // UpdateCountValue()

    #endregion


    #region .  UpdateCubeNameValue()  .
    // -------------------------------------------------------------------------
    //   Method.......:  UpdateCubeNameValue()
    //   Description..:  
    //   Parameters...:  None
    //   Returns......:  Nothing
    // -------------------------------------------------------------------------
    public void UpdateCubeNameValue(GameObject gameObject)
    {
        TextCubeNameValue.text = (gameObject == null) ? "" : gameObject.name;

    }   // UpdateCubeNameValue
    #endregion


    #region .  UpdateFloorPositionValue()  .
    // -------------------------------------------------------------------------
    //   Method.......:  UpdateFloorPositionValue()
    //   Description..:  
    //   Parameters...:  None
    //   Returns......:  Nothing
    // -------------------------------------------------------------------------
    public void UpdateFloorPositionValue(Transform transform)
    {
        TextFloorPositionValue.text = transform.position.ToString();

    }   // UpdateFloorPositionValue
    #endregion


    #region .  UpdateFloorRotationValue()  .
    // --------------------------------------------------------------------
    //   Method.......:  UpdateFloorRotationValue()
    //   Description..:  
    //   Parameters...:  None
    //   Returns......:  Nothing
    // -------------------------------------------------------------------------
    public void UpdateFloorRotationValue(Transform transform)
    {
        TextFloorRotationValue.text = transform.rotation.ToString();

    }   // UpdateFloorRotationValue
    #endregion


    // -------------------------------------------------------------------------
    // Private Methods:
    // ----------------
    //   OnDisable()
    //   OnEnable()
    // -------------------------------------------------------------------------

    #region .  OnDisable()  .
    // -------------------------------------------------------------------------
    //   Method.......:  OnDisable()
    //   Description..:  
    //   Parameters...:  None
    //   Returns......:  Nothing
    // -------------------------------------------------------------------------
    private void OnDisable()
    {
        OnObjectClicked -= this.UpdateCubeNameValue;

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
        OnObjectClicked += this.UpdateCubeNameValue;

    }   // OnEnable()
    #endregion


}   // class UIManager
