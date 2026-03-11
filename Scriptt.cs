using System.Runtime.CompilerServices;
using UnityEngine;

public class Scriptt : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //x = 0;
        print("algo paso");

        Debug.LogWarning("Algo salio medianamente mal");
        Debug.LogError("Algo salio muy mal");
    }

    // Update is called once per frame
    void Update()
    {
        //x = x + 1;
        //Debug.Log(x);

        Debug.Log("Hola desde Update");
    }

    private void FixedUpdate()
    {
        Debug.LogWarning("hola desde Fixed Update cada 50 frames");
    }

    private void LateUpdate()
    {
        Debug.Log("hola desde Late Update");
    }

    private void OnEnable()
    {
        Debug.LogWarning("el objeto ha sido habilitado");
    }

    private void OnDisable()
    {
        Debug.LogWarning("el objeto ha sido inhabilitado");
    }
}