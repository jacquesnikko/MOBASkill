using UnityEngine;

public class MOBACamera : MonoBehaviour
{
    [Header("Targeting")]
    public Transform playerTarget; // The camera will follow this
    public Vector3 offset = new Vector3(0f, 20f, -15f); // Maintains the isometric angle
    public bool isLockedOnPlayer = false; 

    [Header("Panning Settings")]
    public float panSpeed = 20f;
    public float panBorderThickness = 15f;

    [Header("Zoom Settings")]
    public float scrollSpeed = 2000f;
    public float minY = 10f; 
    public float maxY = 40f; 

    [Header("Map Boundaries")]
    public float mapLimitX = 50f; 
    public float mapLimitZ = 50f;

    // We use LateUpdate for cameras so it moves AFTER the player moves, preventing jitter
    void LateUpdate() 
    {
        // --- 1. DOTA CAMERA LOCK LOGIC ---
        // Press 'Y' to toggle a permanent hard lock
        if (Input.GetKeyDown(KeyCode.Y))
        {
            isLockedOnPlayer = !isLockedOnPlayer;
        }

        // Hold 'Space' to temporarily center on the hero
        if (Input.GetKey(KeyCode.Space))
        {
            isLockedOnPlayer = true;
        }
        else if (Input.GetKeyUp(KeyCode.Space))
        {
            // When you let go of Space, return to free-panning (unless 'Y' was toggled)
            isLockedOnPlayer = false; 
        }

        // --- 2. SCROLL WHEEL ZOOM ---
        float scroll = Input.GetAxis("Mouse ScrollWheel");
        offset.y -= scroll * scrollSpeed * Time.deltaTime;
        offset.y = Mathf.Clamp(offset.y, minY, maxY);

        // --- 3. MOVEMENT LOGIC ---
        if (isLockedOnPlayer && playerTarget != null)
        {
            // Snap the camera to the player's position plus the angled offset
            transform.position = playerTarget.position + offset;
        }
        else
        {
            // Free Panning Mode
            Vector3 pos = transform.position;
            bool isPanning = false;

            if (Input.GetKey(KeyCode.W) || Input.mousePosition.y >= Screen.height - panBorderThickness) { pos.z += panSpeed * Time.deltaTime; isPanning = true; }
            if (Input.GetKey(KeyCode.S) || Input.mousePosition.y <= panBorderThickness) { pos.z -= panSpeed * Time.deltaTime; isPanning = true; }
            if (Input.GetKey(KeyCode.D) || Input.mousePosition.x >= Screen.width - panBorderThickness) { pos.x += panSpeed * Time.deltaTime; isPanning = true; }
            if (Input.GetKey(KeyCode.A) || Input.mousePosition.x <= panBorderThickness) { pos.x -= panSpeed * Time.deltaTime; isPanning = true; }

            // If the player tries to edge-pan, break the hard camera lock automatically!
            if (isPanning && isLockedOnPlayer && !Input.GetKey(KeyCode.Space))
            {
                isLockedOnPlayer = false;
            }

            pos.y = offset.y; // Keep the current zoom level
            pos.x = Mathf.Clamp(pos.x, -mapLimitX, mapLimitX);
            pos.z = Mathf.Clamp(pos.z, -mapLimitZ, mapLimitZ);

            transform.position = pos;
        }
    }
}