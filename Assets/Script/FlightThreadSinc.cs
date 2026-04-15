using UnityEngine;
using System.Collections.Generic;
using UnityEngine.InputSystem;
using Unity.Collections;
using UnityEngine.EventSystems;
using System.Threading;
using Unity.VisualScripting;
using System.IO;

public class FlightThreadSinc : MonoBehaviour
{
    public float speed = 50.0f;
    public float rotationSpeed = 100f;
    public Transform cameraTransform;
    public Vector2 movementImput;

    //cntrol de iteraciones
    public int turbulenceInteractions = 1000000;

    //lista de vectors de posicion calculaDOS
    private List<Vector3> turbulenceForces = new List<Vector3>();

    //VARIABLES PARA MANIPULAR EL HILO SECUNDARIO

    private Thread turbulenceThread; // La instancia del hilo seundario
    private bool isTurbulenceRunning = false; // Bandera para saber 
    private bool stopTurbulenceThread = false; //Bandera para saber 
    private float capturedTime; // Variable para almacenar el tiempo transcurrido

    //Bandera de control sobre lectura
    public bool read = false;
    public bool write = false;
    private object filelock = new object();
    //Ruta de almacenamiento de archivo
    string filepath;

    // metodof para mober la nave

    public void OnMovement(InputValue value)
    {
        movementImput = value.Get<Vector2>();
    }



    void Start()
    {
        filepath = Application.dataPath + "/TurbulenceData.txt";
        Debug.Log("Rura al archivo:" + filepath);
    }



    void Update()
    {
        if (cameraTransform == null)
        {
            Debug.LogError("No hay camara asignada");
            return;
        }

        //Actividad 1: Proceso en hilo secundario

        //Tiempo transcurrido
        capturedTime = Time.time;

        //Proceso pesado en hilo secundario
        if (isTurbulenceRunning)
        {
            isTurbulenceRunning = true;
            stopTurbulenceThread = false;

            turbulenceThread = new Thread(() => SimulateTurbulence(capturedTime));
            turbulenceThread.Start();
        }



        //MOVER LA NAVE LINEALMENTE

        Vector3 moveDirection = cameraTransform.forward * movementImput.y * speed * Time.deltaTime;
        this.transform.position += moveDirection;

        //Mover la nave en rotacion
        float yaw = movementImput.x * rotationSpeed * Time.deltaTime;
        this.transform.Rotate(0, yaw, 0);

        //Actividad 3: sincronizar hilos

        if(write && !read)
        {
            TryReadFile();
            read = true;
        }

    }
    public void SimulateTurbulence(float time)
    {
        turbulenceForces.Clear();

        //Repeticiones

        for (int i = 0; i < turbulenceInteractions; i++)
        {
            //Verificar si se debe detener el hilo

            if (stopTurbulenceThread)
            {
                break;
            }

            Vector3 force = new Vector3(
                Mathf.PerlinNoise(i * 0.001f, time) * 2 - 1,
                Mathf.PerlinNoise(i * 0.002f, time) * 2 - 1,
                Mathf.PerlinNoise(i * 0.003f, time) * 2 - 1
                );

            turbulenceForces.Add(force);
        }
        Debug.Log("Iniciando simulacion de turbulencia");

        Debug.Log("Escribiendo archivo...");
        //Actividad 3: Metodo para la lectura del arhivo


        //Escritura del archivo
        lock (filelock)
        {
            //Escritura de archivo
            using (StreamWriter writer = new StreamWriter(filepath, false))
            {
                foreach (var force in turbulenceForces)
                {
                    writer.WriteLine(force.ToString());
                }
                writer.Flush();
            }
        }
        Debug.Log("Archivo escrito");

        isTurbulenceRunning = false;
        write = true;
    }
    void TryReadFile()
    {
        try
        {
            lock (filelock) 
            { 
                if (File.Exists(filepath))
                { 
                    string content = File.ReadAllText(filepath);
                    Debug.Log("Archivo leido" + content);
                }
                else
                {
                    Debug.LogError("Ocurrio un problema");
                }
            }
            
            
        }
        catch (IOException ex)
        {
            Debug.LogError("Error de acceso al archivo" + ex.Message);
        }
    }

    private void OnDestroy()
    {
        //Indicar eñ cierre del hilo secundario
        stopTurbulenceThread = true;

        //Verificar si el hio existe y se esta ejecutando
        if (turbulenceThread != null && turbulenceThread.IsAlive)
        {
            turbulenceThread.Join();
        }

    }
}