using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class InitialCameraBounds : MonoBehaviour
{
    public Camera mainCamera; // Assign the camera in the Inspector.
    public BoxCollider2D bounds; // The Box Collider2D that represents the camera boundaries.

    private Vector2 minBounds, maxBounds;

    void Start()
    {
        CalculateCameraBounds();
    }

    void Update()
    {
        float clampedX = Mathf.Clamp(mainCamera.transform.position.x, minBounds.x, maxBounds.x);
        float clampedY = Mathf.Clamp(mainCamera.transform.position.y, minBounds.y, maxBounds.y);

        mainCamera.transform.position = new Vector3(clampedX, clampedY, mainCamera.transform.position.z);
    }

    void CalculateCameraBounds()
    {
        Bounds boundsBox = bounds.bounds;
        minBounds = boundsBox.min;
        maxBounds = boundsBox.max;
    }
}




