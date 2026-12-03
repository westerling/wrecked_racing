using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class Health : CarComponent
{
    public event Action<CarStatus, PlayerCar> CarHealthStatus;
    public event Action<float, float> CarHealthChanged;
    public event Action<CarDamageZone, float> DamageZoneHealthChanged;

    [Header("Sounds")]
    [SerializeField]
    private Sound m_ExplosionSound;

    private CarStatus m_CarStatus;

    private float m_HealthPoints;
    private float m_DamageZoneHealthPoints;

    private readonly Dictionary<CarDamageZone, float> m_DamageZones = new Dictionary<CarDamageZone, float>();
    
    public float HealthPoints
    {
        get => m_HealthPoints;
        set => m_HealthPoints = value;
    }

    protected override void Awake()
    {
        base.Awake();
    }

    public void Damage(float amount, Vector3 hitPosition)
    {
        if (m_CarStatus == CarStatus.Inactive)
        {
            return;
        }

        var damageZone = GetDamageZone(hitPosition);

        UpdateHealth(amount);
        UpdateDamageZone(damageZone, amount);

        CheckDamage();
    }

    public void Damage(float maxDamage, float explosionRadius, float distance)
    {
        if (m_CarStatus == CarStatus.Inactive)
        {
            return;
        }

        var distanceRatio = distance / explosionRadius;
        var minDamage = maxDamage / 10;

        var amount = Mathf.Lerp(maxDamage, minDamage, distanceRatio);

        UpdateHealth(amount);

        var damageZones = new List<CarDamageZone>(m_DamageZones.Keys);
        
        foreach (var damageZone in damageZones)
        {
            UpdateDamageZone(damageZone, amount);
        }

        CheckDamage();
    }

    private void UpdateHealth(float amount)
    {
        HealthPoints -= amount;
        var healthRatio = HealthPoints / Car.Stats.HealthPoints;
        CarHealthChanged?.Invoke(HealthPoints, healthRatio);
    }

    private void UpdateDamageZone(CarDamageZone damageZone, float amount)
    {
        m_DamageZones[damageZone] -= amount;

        DamageZoneHealthChanged?.Invoke(damageZone, m_DamageZones[damageZone] / m_DamageZoneHealthPoints);
    }

    public CarDamageZone GetDamageZone(Vector3 hitPosition)
    {
        Vector3 localHitPosition =
            Car.CenterOfMass.InverseTransformPoint(hitPosition);

        if (Mathf.Abs(localHitPosition.z) > Mathf.Abs(localHitPosition.x))
        {
            return localHitPosition.z > 0
                ? CarDamageZone.Front
                : CarDamageZone.Rear;
        }

        return localHitPosition.x > 0
            ? CarDamageZone.Right
            : CarDamageZone.Left;
    }

    public void ResetHealth()
    {
        HealthPoints = Car.Stats.HealthPoints;
        m_DamageZoneHealthPoints = Car.Stats.HealthPoints / 2;
        m_CarStatus = CarStatus.Active;
        CarHealthChanged?.Invoke(HealthPoints, 1);

        ResetZones();

        if (Car is PlayerCar playerCar)
        {
            CarHealthStatus?.Invoke(m_CarStatus, playerCar);
        }
    }

    private void ResetZones()
    {
        if (m_DamageZones.Any())
        {
            m_DamageZones.Clear();
        }

        foreach (var damageZone in (CarDamageZone[])Enum.GetValues(typeof(CarDamageZone)))
        {
            m_DamageZones.Add(damageZone, m_DamageZoneHealthPoints);
            DamageZoneHealthChanged?.Invoke(damageZone, 1);
        }
    }
        
    private void CheckDamage()
    {
        if (m_CarStatus == CarStatus.Active)
        {
            if (HealthPoints <= 0)
            {
                m_CarStatus = CarStatus.Inactive;
                
                Explode();
                
                if (Car is PlayerCar playerCar)
                {
                    CarHealthStatus?.Invoke(m_CarStatus, playerCar);
                }
            }
        }
    }

    private void Explode()
    {
        var explosionPos = transform.position;
        var explosion = FxPool.Current.GetPooledObjectOfType(ParticleType.Explosion_m);

        if (explosion != null)
        {
            explosion.transform.position = explosionPos;
            explosion.SetActive(true);

            SoundFxManager.Current.PlaySoundClip(m_ExplosionSound, transform);
        }
    }
}
