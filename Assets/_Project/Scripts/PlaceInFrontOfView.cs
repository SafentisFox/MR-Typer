using UnityEngine;

public class PlaceInFrontOfView : MonoBehaviour
{
    [Header("CenterEyeAnchor")]
    public Transform headCamera;

    [Header("Distance to head")]
    public Vector3 offset = new Vector3(1,1,1.2f);

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        Vector3 startPos = new Vector3(headCamera.transform.position.x, headCamera.transform.position.y, headCamera.transform.position.z);
        Vector3 lookingAt = headCamera.forward.normalized;

        Vector3 finalPos = startPos + lookingAt * offset.z;

        transform.position = finalPos;

        transform.LookAt(startPos);
    }
}
