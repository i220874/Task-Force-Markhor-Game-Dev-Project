using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MouseMovement : MonoBehaviour
{
    [Header("Mouse Settings")]
    public float mouseSenestivity = 100f;

    float xRotation = 0f;
    float yRotation = 0f;

    [SerializeField] private float topClamp = -90f;
    [SerializeField] private float bottomClamp = 90f;
    void Start()
    {
        // locking the cursor
        Cursor.lockState = CursorLockMode.Locked;
    }

    
    void Update()
    {
        float mouseX = Input.GetAxis("Mouse X") * mouseSenestivity * Time.deltaTime;
        float mouseY = Input.GetAxis("Mouse Y") * mouseSenestivity * Time.deltaTime;

        xRotation -= mouseY;

        xRotation = Mathf.Clamp(xRotation, topClamp, bottomClamp);

        yRotation += mouseX;

        transform.localRotation = Quaternion.Euler(xRotation, yRotation, 0f);
    }
}
