using System;
using UnityEngine;

public class CarVisualsBase : CarComponent
{
    [SerializeField]
    private CarPart[] m_CarParts;

    public CarPart[] CarParts
    {
        get => m_CarParts;
    }

    protected override void Awake()
    {
        base.Awake();
        AddListeners();

        foreach (var carPart in m_CarParts)
        {
            carPart.SetupCarPart(transform);
        }
    }

    private void ResetCarParts()
    {
        foreach (var carPart in CarParts)
        {
            carPart.ResetTransformAndPosition();
        }
    }

    private void OnDamageZoneHealthChanged(CarDamageZone zone, float currentHealthRatio)
    {
        foreach (var carPart in m_CarParts)
        {
            if (carPart.DamageZone == zone)
            {
                if (!carPart.Detached)
                {
                    if (currentHealthRatio < carPart.Threshold)
                    {
                        carPart.DetachComponent(true);
                    }
                }
            }
        }
    }

    private void AddListeners()
    {
        if (Car is PlayerCar playerCar)
        {
            playerCar.Health.DamageZoneHealthChanged += OnDamageZoneHealthChanged;
            playerCar.Health.CarHealthStatus += OnCarlHealthStatusChanged;
        }
    }

    private void OnCarlHealthStatusChanged(CarStatus status, PlayerCar car)
    {
        if (status == CarStatus.Active)
        {
            ResetCarParts();
        }
    }

    private void RemoveListeners()
    {
        if (Car is PlayerCar playerCar)
        {
            playerCar.Health.DamageZoneHealthChanged -= OnDamageZoneHealthChanged;
            playerCar.Health.CarHealthStatus -= OnCarlHealthStatusChanged;
        }
    }

    private void OnDestroy()
    {
        RemoveListeners();
    }
}
