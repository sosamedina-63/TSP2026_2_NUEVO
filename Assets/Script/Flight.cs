using UnityEngine;
using System.Collections.Generic;
using UnityEngine.InputSystem;
using Unity.Collections;
using UnityEngine.EventSystems;

public class Flight : MonoBehaviour
{
    public float speed = 50.0f;
    public float rotationSpeed = 100f;
    public Transform cameraTransform;
    public Vector2 movementImput;

    //cntrol de iteraciones
    public int turbulenceInteractions = 1000000;
    
    //lista de vectors de posicion calculaDOS
    private List<Vector3> turbulenceForces = new List<Vector3>();

    // metodof para mober la nave

    public void OnMovement(InputValue value)
    {
        movementImput = value.Get<Vector2>();
    }



    void Start()
    {
        
    }

   

    void Update()
    {
        if(cameraTransform == null)
        {
            Debug.LogError("No hay camara asignada");
            return;
        }

        //Actividad 1: Proceso pesado que consume recursos
        SimulateTurbulence();
        //MOVER LA NAVE LINEALMENTE

        Vector3 moveDirection = cameraTransform.forward * movementImput.y * speed * Time.deltaTime;
        this.transform.position += moveDirection;

        //Mover la nave en rotacion
        float yaw = movementImput.x * rotationSpeed * Time.deltaTime;
        this.transform.Rotate(0, yaw, 0);
        

    }
    public void SimulateTurbulence()
    {
        turbulenceForces.Clear();

        //Repeticiones

        for (int i = 0; i < turbulenceInteractions; i++)
        {
            Vector3 force = new Vector3(
                Mathf.PerlinNoise(i * 0.001f, Time.time)*2-1,
                Mathf.PerlinNoise(i * 0.002f, Time.time)*2-1,
                Mathf.PerlinNoise(i * 0.003f, Time.time) * 2 - 1
                );

            turbulenceForces.Add(force);
        }
    }

}
