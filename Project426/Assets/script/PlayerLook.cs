using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerLook : MonoBehaviour
{
    public Camera cam;
    private float xrotation = 0f;
    public float xsensitivity = 30f;
    public float ysensitivity = 30f;

  public void ProcessLook(Vector2 input)
    {
        float mousex = input.x;
        float mousey = input.y;
        xrotation -= (mousey * Time.deltaTime) * ysensitivity;
        xrotation = Mathf.Clamp(xrotation, -80f, 80f);
        cam.transform.localRotation = Quaternion.Euler(xrotation, 0, 0);
        transform.Rotate(Vector3.up * (mousex * Time.deltaTime) * xsensitivity);

    }
}
