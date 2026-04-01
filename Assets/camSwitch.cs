using UnityEngine;
using Cinemachine;

public class camSwitch : MonoBehaviour
{
    public Transform player;
    public CinemachineVirtualCamera activeCam;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void OnTriggerEnter(Collider other)
    {
        Debug.Log("Trigger entered by: " + other.name);
        if (other.CompareTag("Player"))
        {
            activeCam.Priority = 1;
            Debug.Log("Camera priority set to 1 for: " + activeCam.name);
        }
    }
    private void OnTriggerExit(Collider other)
    {
        Debug.Log("Trigger exited by: " + other.name);
        if (other.CompareTag("Player"))
        {
            activeCam.Priority = 0;
            Debug.Log("Camera priority set to 0 for: " + activeCam.name);
        }
    }
}
