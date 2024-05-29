using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Enemigo : MonoBehaviour, IPresentacion, ITakeDamage
{
    public Scriptable_Enemigo enemigoData;
    private int vida;

    private void Awake()
    {
        vida = enemigoData.Vida;
    }

    public void Accion()
    {
        Debug.Log(enemigoData.Nombre);
        Debug.Log(enemigoData.Vida);
        Debug.Log(enemigoData.Saludo);
        Debug.Log(enemigoData.Daño);
    }

    public void RecibirDaño(int damage)
    {
        vida -= damage;
        if (vida <= 0)
        {
            Destroy(this.gameObject);
        }
    }

}
