using UnityEngine;
using System.Collections;

public class RayShooter : MonoBehaviour 
{
    private Camera _camera;
    private bool cursorLocked = false;

    void Start() 
    {
        _camera = GetComponent<Camera>();
        LockCursor();	
    }

    void OnGUI()
    {
        int size = 12;
        float posX = _camera.pixelWidth / 2 - size / 4;
        float posY = _camera.pixelHeight / 2 - size / 2;
        GUI.Label(new Rect(posX, posY, size, size), "*");
    }

    void Update() 
    {
        if (Input.GetMouseButtonDown(0)) 
        {
            Vector3 point = new Vector3(_camera.pixelWidth / 2, _camera.pixelHeight / 2, 0);
            Ray ray = _camera.ScreenPointToRay(point);
            RaycastHit hit;

            if (Physics.Raycast(ray, out hit)) 
            {
                GameObject hitObject = hit.transform.gameObject;

                // DEBUG: what did we hit?
                Debug.Log("Hit object: " + hitObject.name);

                IReactiveTarget reactiveTarget = hitObject.GetComponent<IReactiveTarget>();

                if (reactiveTarget != null)
                {
                    Debug.Log("Reactive target found, calling ReactToHit()");
                    reactiveTarget.ReactToHit();
                }
                else
                {
                    Debug.Log("No ReactiveTarget on this object");
                    StartCoroutine(SphereIndicator(hit.point));
                }
            }
        }

        if (Input.GetKeyDown(KeyCode.C))
            LockCursor();
    }

    private IEnumerator SphereIndicator(Vector3 pos) 
    {
        GameObject sphere = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        sphere.transform.position = pos;

        yield return new WaitForSeconds(1);

        Destroy(sphere);
    }

    void LockCursor()
    {
        if (!cursorLocked)
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
            cursorLocked = true;
        }
        else
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
            cursorLocked = false;
        }
    }
}