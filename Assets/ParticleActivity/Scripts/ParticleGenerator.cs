using System.Collections.Generic;
using UnityEngine;

public class ParticlesController : MonoBehaviour
{
    [Header("genaration configuration")]
    public int numberOfParticles = 30;
    public float baseVelocity = 15f;
    public float baseAngle = 90f; //  arriba
    public float lifeTime = 3f;
    public float gravity = 9.8f;

    [Header("particle prefab")]
    public GameObject particlePrefab;

    private List<Particle> activeParticles = new List<Particle>();

    void Update()
    {
        // espacio
        if (Input.GetKeyDown(KeyCode.Space))
        {
            CreateParticleExplotion();
        }

        // 
        for (int i = activeParticles.Count - 1; i >= 0; i--)
        {
            Particle p = activeParticles[i];

            UpdateParticlePosition(p, Time.deltaTime);

            if (p.activeTime > p.maxLifeTime)
            {
                Destroy(p.gameObject);
                activeParticles.RemoveAt(i);
            }
        }
    }

    void CreateParticleExplotion()
    {
        for (int i = 0; i < numberOfParticles; i++)
        {
            // variacuion
            float randomVelocity = baseVelocity + Random.Range(-5f, 5f);
            float randomLifeTime = lifeTime + Random.Range(-0.5f, 0.5f);
            float randomAngle = baseAngle + Random.Range(-45f, 45f);

            // giro 360 grados para el 3D
            float randomRotacion = Random.Range(0f, 360f);

            GameObject newParticleObj = Instantiate(particlePrefab, transform.position, Quaternion.identity);
            Particle p = newParticleObj.GetComponent<Particle>();


            p.Init(randomVelocity, randomAngle, randomRotacion, randomLifeTime, gravity, transform.position);

            activeParticles.Add(p);
        }
    }

    void UpdateParticlePosition(Particle p, float deltaTime)
    {
        p.activeTime += deltaTime;

        float t = p.activeTime;
        float v0 = p.initialVelocity;


        float elev = p.initialAngleElevation;
        float rot = p.initialAngleRotacion;


        float vHorizontal = v0 * Mathf.Cos(elev);


        float x = p.initialPosition.x + (vHorizontal * Mathf.Cos(rot) * t);
        float z = p.initialPosition.z + (vHorizontal * Mathf.Sin(rot) * t);


        float y = p.initialPosition.y + (v0 * Mathf.Sin(elev) * t) - (0.5f * p.gravity * t * t);

        p.transform.position = new Vector3(x, y, z);
    }
}
