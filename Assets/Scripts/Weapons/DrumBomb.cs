using System.Collections;
using UnityEngine;

public class DrumBomb : Ammunition
{
    [SerializeField]
    private float m_Radius = 8f;

    [SerializeField]
    private float m_MaxDamage = 50;

    [SerializeField]
    private float m_Power = 300000f;

    [SerializeField]
    private float m_UpwardsModifier = 5000f;

    [Header("Sounds")]
    [SerializeField]
    private Sound m_ExplosionSound;

    private bool m_Active;

    private void Awake()
    {
        AmmunitionType = AmmunitionType.Drumbomb;
    }

    public void ActivateBarrel()
    {
        StartCoroutine(ActivateAfterDelay());
    }

    protected IEnumerator ActivateAfterDelay()
    {
        m_Active = false;
        yield return new WaitForSeconds(0.5f);
        m_Active = true;
    }

    protected virtual void Explode()
    {
        ExplosionHelper.Explode(transform, m_MaxDamage, m_Radius, m_Power, m_UpwardsModifier);
        SoundFxManager.Current.PlaySoundClip(m_ExplosionSound, transform);

        m_Active = false;
        Deactivate();
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!m_Active)
        {
            return;
        }

        Explode();
    }
}
