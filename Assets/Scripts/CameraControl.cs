using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraController : MonoBehaviour
{
    public Transform playerBody;
    public Transform cameraPivot;
    public float sensitivity = 2.0f;
    public float maxYAngle = 60.0f;

    [Header("Camera Modes")]
    public bool isFirstPerson = true;
    public float firstPersonHeight = 1.6f;
    public float thirdPersonDistance = 3.0f;
    public float thirdPersonHeight = 3.5f;
    public KeyCode switchModeKey = KeyCode.Tab;

    private float rotationX = 0.0f;
    private Renderer playerRenderer;
    private Vector3 originalCameraPos;
    private Quaternion originalCameraRot;

    private void Start()
    {

        originalCameraPos = cameraPivot.localPosition;
        originalCameraRot = cameraPivot.localRotation;
        
        
        playerRenderer = playerBody.GetComponentInChildren<Renderer>();
    }

        private void Update()
    {
        if (Cursor.lockState != CursorLockMode.None)
        {
            float mouseX = Input.GetAxis("Mouse X");
            float mouseY = Input.GetAxis("Mouse Y");


        if (Input.GetKeyDown(switchModeKey))
        {
            isFirstPerson = !isFirstPerson;
            UpdateCameraMode();
        }


        playerBody.Rotate(Vector3.up, mouseX * sensitivity, Space.World);


                    rotationX -= mouseY * sensitivity;
            rotationX = Mathf.Clamp(rotationX, -maxYAngle, maxYAngle);
            cameraPivot.localRotation = Quaternion.Euler(rotationX, 0.0f, 0.0f);
        }
    }

    private void UpdateCameraMode()
    {
        if (isFirstPerson)
        {

            cameraPivot.localPosition = new Vector3(0, firstPersonHeight, 0);
            if (playerRenderer != null)
                playerRenderer.enabled = false;
        }
        else
        {

            cameraPivot.localPosition = originalCameraPos;
            cameraPivot.localRotation = originalCameraRot;
            if (playerRenderer != null)
                playerRenderer.enabled = true;
        }
    }
}
