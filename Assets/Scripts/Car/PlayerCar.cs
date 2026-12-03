using System;
using UnityEngine;

public class PlayerCar : Car
{
    [SerializeField]
    private Transform m_WeaponTransform;

    [SerializeField]
    private WeaponManager m_WeaponManager;

    [SerializeField]
    private Targeter m_Targeter;

    [SerializeField]
    private MeshRenderer[] m_ColorRenderers;

    [SerializeField]
    private Transform m_RayOriginFront;

    [SerializeField]
    private Transform m_RayOriginRear;

    private Player m_Player;

    private bool m_RaceActive = false;
    private float m_Timer;
    private bool m_DeathTimerEnabled;


    public WeaponManager WeaponManager
    {
        get => m_WeaponManager;
    }

    public Transform WeaponTransform
    {
        get => m_WeaponTransform;
    }

    public Targeter Targeter
    {
        get => m_Targeter;
    }

    public Player Player
    {
        get => m_Player;
        set => m_Player = value;
    }

    public Transform RayOriginRear
    {
        get => m_RayOriginRear;
    }

    public Transform RayOriginFront
    {
        get => m_RayOriginFront;
    }

    protected override void Awake()
    {
        base.Awake();

        AddListeners();

        IsAi = false;
    }

    private void Start()
    {
        SetMaterial();
        AddLateListeners();
    }

    public void DisableDeathTimer()
    {
        m_DeathTimerEnabled = false;
        m_Timer = 0;
    }

    public void EnableDeathTimer()
    {
        m_DeathTimerEnabled = false;
        m_Timer = 0;
    }

    private void SetMaterial()
    {
        var newMaterial = ColorManager.Current.GetMaterial(m_Player.Color);

        foreach (var colorRenderer in m_ColorRenderers)
        {
            colorRenderer.material = newMaterial;
        }
    }

    private void Update()
    {
        CheckStationaryCar();
    }

    private void CheckStationaryCar()
    {
        if (!m_RaceActive || !m_DeathTimerEnabled)
        {
            return;
        }

        if (CurrentSpeed < 1)
        {
            m_Timer += Time.deltaTime;

            if (m_Timer >= 50000)
            {
                Health.Damage(float.MaxValue, transform.position);
                m_Timer = 0;
            }
        }
        else
        {
            m_Timer = 0f;
        }
    }

    private void AddListeners()
    {
        RaceManager.Current.RaceStatusChanged += OnRaceStatusChanged;
    }

    private void AddLateListeners()
    {
        InputManager.Pause += OnPause;
    }

    private void OnPause()
    {
        if (RaceManager.Current.RaceStatus == RaceStatus.Race)
        {
            GameManager.Current.SetGameState(GameState.Menu);
            RaceManager.Current.PauseTime(true);
            MenuManager.Current.AddMenu(MenuType.PauseMenu, MenuLoadMode.Single);
        }
    }

    private void OnRaceStatusChanged(RaceStatus raceStatus)
    {
        m_Timer = 0;
        switch (raceStatus)
        {
            case RaceStatus.Race:
                m_DeathTimerEnabled = true;
                m_RaceActive = true;
                break;
            default:
                m_RaceActive = false;
                break;
        }
    }

    private void RemoveListeners()
    {
        InputManager.Pause -= OnPause;
        RaceManager.Current.RaceStatusChanged -= OnRaceStatusChanged;
    }

    private void OnDestroy()
    {
        RemoveListeners();
    }
}
