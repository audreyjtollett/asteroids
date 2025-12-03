using UnityEngine;

public class NuclearAsteroidSpawner : MonoBehaviour
{
    public ParticleSystem ps;
    public GameObject asteroidPrefab;

    ParticleSystem.Particle[] particles;

    void Start()
    {
        particles = new ParticleSystem.Particle[ps.main.maxParticles];
        Debug.Log("Spawner started.");
    }

    void LateUpdate()
    {
        int count = ps.GetParticles(particles);

        for (int i = 0; i < count; i++)
        {
            Vector3 worldPos = ps.transform.TransformPoint(particles[i].position);

            GameObject asteroid = Instantiate(asteroidPrefab, worldPos, Quaternion.identity);

            if (asteroid.TryGetComponent<Rigidbody2D>(out var rb2D))
            {
                // Apply velocity in 2D
                Vector2 worldVel2D = ps.transform.TransformVector(particles[i].velocity);
                rb2D.linearVelocity = worldVel2D;
            }

 
            particles[i].remainingLifetime = 0;
        }

        ps.SetParticles(particles, count);
    }
}
