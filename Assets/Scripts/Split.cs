using UnityEngine;

public class Split : MonoBehaviour
{
    public GameObject deathEffectPrefab; // Assign your death effect prefab in the Inspector
    private ParticleSystem mainParticleSystem;
    private ParticleSystem.Particle[] particles;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        mainParticleSystem = GetComponent<ParticleSystem>();
        if (mainParticleSystem == null)
        {
            Debug.LogError("ParticleSystem component not found on this GameObject.");
            enabled = false; // Disable the script if no ParticleSystem is found
        }
        particles = new ParticleSystem.Particle[mainParticleSystem.main.maxParticles];      
    }

    // Update is called once per frame
    void Update()
    {
         int numParticlesAlive = mainParticleSystem.GetParticles(particles);

            for (int i = 0; i < numParticlesAlive; i++)
            {
                // Check if a particle is about to die (e.g., remaining lifetime is very low)
                if (particles[i].remainingLifetime <= Time.deltaTime * 1.5f && particles[i].remainingLifetime > 0) 
                {
                    // Instantiate the death effect at the particle's position
                    if (deathEffectPrefab != null)
                    {
                        Debug.Log("asteroid split triggered");
                        Instantiate(deathEffectPrefab, particles[i].position, Quaternion.identity);
                    }
                }
            }
    }
}
