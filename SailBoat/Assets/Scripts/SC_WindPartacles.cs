using UnityEngine;


// Made by Jordan

[RequireComponent(typeof(ParticleSystem))]
public class WindParticles : MonoBehaviour
{
    [SerializeField] private float mParticlesPerUnitWind = 1f;

    private ParticleSystem mParticles;
    private WindManager mWindManager;
    private Vector3 mLastWind;

    private void Start()
    {
        mParticles = GetComponent<ParticleSystem>();
        mWindManager = FindAnyObjectByType<WindManager>();
    }

    private void Update()
    {
        Vector3 wind = mWindManager.GetWind();
        if (wind == mLastWind) return;
        mLastWind = wind;

        float magnitude = wind.magnitude;

        var main = mParticles.main;
        main.emitterVelocity = wind;
        main.gravityModifier = -0.05f;

        var emission = mParticles.emission;
        emission.rateOverTime = Mathf.FloorToInt(mParticlesPerUnitWind * magnitude);

        var trails = mParticles.trails;
        trails.lifetime = magnitude;
    }
}