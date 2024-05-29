using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class Movimiento : MonoBehaviour
{
    [SerializeField] private float speed = 5f;
    [SerializeField] private float DistanciaRaycast = 5f;
    [SerializeField] private float DistanciaOverlap = 3f;
    [SerializeField] private int daño = 5;
    private Rigidbody2D Rigid2D;

    void Start()
    {
        Rigid2D = GetComponent<Rigidbody2D>();
    }
    void Update()
    {
        if (Input.GetKey(KeyCode.R)) 
        {
            InteractuarConObjeto();
        }

        if (Input.GetKey(KeyCode.E)) 
        {
            Atacar();
        }
        Moverse();
        
    }

    private void InteractuarConObjeto()
    {
        RaycastHit2D hit = Physics2D.Raycast(transform.position, Vector2.up, DistanciaRaycast);
        Debug.DrawRay(transform.position, Vector2.up * DistanciaRaycast, Color.red);

        if (hit.collider.GetComponent<IPresentacion>() != null)
        {
            Debug.Log("Presentación" + hit.collider.name);

            hit.collider.GetComponent<IPresentacion>().Accion();
        }
        else
            Debug.Log("No se está interactuando con ningún objeto");
    }

    void Atacar()
    {
        Collider2D[] hitcolliders = Physics2D.OverlapCircleAll(transform.position, DistanciaOverlap);

        foreach (var hitcollider in hitcolliders)
        {
            if (hitcollider.GetComponent<ITakeDamage>() != null)
            {
                Debug.Log("Pegó en el objetivo" + hitcollider.name);
                hitcollider.GetComponent<ITakeDamage>().RecibirDaño(daño);
            }
        }
    }
    void Moverse()
    {
        float horizontalInput = Input.GetAxis("Horizontal");

        Vector3 newPosition = transform.position + new Vector3(horizontalInput * speed * Time.deltaTime, 0, 0);

        transform.position = newPosition;
    }
}
