using System.Collections;
using UnityEngine;

public class Mine : Ammunition
{
    [Header("Explosion")]
    [SerializeField]
    private float m_Radius = 10f;

    [SerializeField]
    private float m_MaxDamage = 50;

    [SerializeField]
    private float m_Power = 300000f;

    [SerializeField]
    private float m_UpwardsModifier = 50000f;

    [Header("Sounds")]
    [SerializeField]
    private Sound m_ExplosionSound;

    [SerializeField]
    private GameObject m_GreenLight;

    [SerializeField]
    private GameObject m_RedLight;

    [SerializeField]
    private GameObject m_NeutralLight;

    private float m_SafeTimer = 2f;
    private float m_FlashTimer = 1f;
    private bool m_Active = false;

    private void Awake()
    {
        AmmunitionType = AmmunitionType.Mine;
    }

    private void Update()
    {
        if (m_Active)
        {
            m_FlashTimer -= Time.deltaTime;

            if (m_FlashTimer < 0)
            {
                m_RedLight.SetActive(!m_RedLight.activeInHierarchy);
                m_NeutralLight.SetActive(!m_NeutralLight.activeInHierarchy);

                m_FlashTimer = 1f;
            }
        }
    }

    public void ActivateMine()
    {
        if (!m_Active)
        {
            return;
        }

        ExplosionHelper.Explode(transform, m_MaxDamage, m_Radius, m_Power, m_UpwardsModifier);
        SoundFxManager.Current.PlaySoundClip(m_ExplosionSound, transform);
        
        Deactivate();
    }

    public void PlaceMine()
    {
        StartCoroutine(SetMineSafety());
    }

    private IEnumerator SetMineSafety()
    {
        m_GreenLight.SetActive(true);
        m_RedLight.SetActive(false);
        m_NeutralLight.SetActive(false);

        m_Active = false;
        yield return new WaitForSeconds(m_SafeTimer);
        m_Active = true;

        m_GreenLight.SetActive(false);
        m_RedLight.SetActive(true);
    }



    private void OnTriggerEnter(Collider other)
    {
        if (other.TryGetComponent(out Car _))
        {
            ActivateMine();
        }
    }
}
