using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraBoundsController : MonoBehaviour
{
    public Camera mainCamera; // Assign the camera in the Inspector.
    public Vector2 newCameraBounds; // Define the new camera bounds.

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            ChangeCameraBounds();
        }
    }

    private void ChangeCameraBounds()
    {
        if (mainCamera != null)
        {
            mainCamera.GetComponent<Camera>().orthographicSize = newCameraBounds.y / 2f;

            Vector3 newCameraPosition = new Vector3(newCameraBounds.x / 2f, newCameraBounds.y / 2f, mainCamera.transform.position.z);
            mainCamera.transform.position = newCameraPosition;
        }
    }
}




