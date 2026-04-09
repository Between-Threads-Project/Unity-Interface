using UnityEngine;

public class WebcamBackground : MonoBehaviour
{
    private WebCamTexture webcam;

    void Start()
    {
        // Crée la texture webcam
        webcam = new WebCamTexture();

        // Récupère le Renderer du Quad
        Renderer rend = GetComponent<Renderer>();

        // Assigne la texture de la webcam au material
        rend.material.mainTexture = webcam;

        // Effet miroir horizontal
        rend.material.mainTextureScale = new Vector2(-1, 1);

        // Démarre la webcam
        webcam.Play();
    }
}