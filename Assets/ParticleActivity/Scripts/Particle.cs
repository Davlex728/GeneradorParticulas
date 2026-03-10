using UnityEngine;

public class Particle : MonoBehaviour
{
    [Header("Datos de la partícula")]
    public float initialVelocity;
    public float initialAngleElevation;
    public float initialAngleRotacion;
    public float maxLifeTime;
    public float activeTime;
    public float gravity;


    public Vector3 initialPosition;


    public void Init(float velocity, float angleDegrees, float rotacionDegrees, float lifeTime, float grav, Vector3 startPos)
    {
        initialVelocity = velocity;
        initialAngleElevation = angleDegrees * Mathf.Deg2Rad; // Convertidor a radianes
        initialAngleRotacion = rotacionDegrees * Mathf.Deg2Rad; // Convertidor a radianes x2
        maxLifeTime = lifeTime;
        gravity = grav;
        activeTime = 0f;
        initialPosition = startPos;

        transform.position = startPos;
    }
}
