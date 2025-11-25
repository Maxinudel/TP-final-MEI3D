using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class rayCast : MonoBehaviour
{
    public Camera playerCamera;         // La cámara del jugador
    public float rayDistance = 100f;    // Alcance del raycast
    public Color colorMirado = Color.green; // Color al mirar el objetivo

    private obj objetivoAnterior;
    private Color colorOriginal;

    void Update()
    {
        Ray ray = new Ray(playerCamera.transform.position, playerCamera.transform.forward);
        RaycastHit hit;

        
        if (Physics.Raycast(ray, out hit, rayDistance))
        {
		    obj objetivo = hit.collider.GetComponent<obj>();
			if (objetivo != null && objetivo.verdadero)
			{
				Renderer rend = objetivo.GetComponent<Renderer>();
				if (rend != null)
				{
					// Guardar color original si es un nuevo objetivo
					if (objetivo != objetivoAnterior)
					{
						if (objetivoAnterior != null)
							objetivoAnterior.GetComponent<Renderer>().material.color = colorOriginal;

						colorOriginal = rend.material.color;
						objetivoAnterior = objetivo;
					}

					rend.material.color = colorMirado;
				}
			}
			else
			{
				RestaurarColor();
			}
        }
        else
        {
            
            RestaurarColor();
        }
    }

    private void RestaurarColor()
    {
        if (objetivoAnterior != null)
        {
            Renderer rendPrev = objetivoAnterior.GetComponent<Renderer>();
            if (rendPrev != null)
                rendPrev.material.color = colorOriginal;

            objetivoAnterior = null;
        }
    }
}