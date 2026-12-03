using System.Collections;
using UnityEngine;

public class ResettableExplodingObject : ResettableObject, IExploding
{
    [Header("Explosion")]
    [SerializeField]
    private float m_Radius = 15f;

    [SerializeField]
    private float m_MaxDamage = 50;

    [SerializeField]
    private float m_Power = 300000f;

    [SerializeField]
    private float m_UpwardsModifier = 50000f;

    [Header("Sounds")]
    [SerializeField]
    private Sound m_ExplosionSound;

    public void Explode()
    {
        ExplosionHelper.Explode(transform, m_MaxDamage, m_Radius, m_Power, m_UpwardsModifier);
        SoundFxManager.Current.PlaySoundClip(m_ExplosionSound, transform);

        transform.gameObject.SetActive(false);
    }

    public void Explode(float delay, float effectMultiplier)
    {
        StartCoroutine(ExplosionEnumerator(delay, effectMultiplier));
    }

    private IEnumerator ExplosionEnumerator(float delay, float effectMultiplier)
    {
        yield return new WaitForSeconds(delay);

        ExplosionHelper.Explode(transform, m_MaxDamage * effectMultiplier, m_Radius * effectMultiplier, m_Power * effectMultiplier, m_UpwardsModifier);
        SoundFxManager.Current.PlaySoundClip(m_ExplosionSound, transform);

        transform.gameObject.SetActive(false);
    }

    protected override void ResetObject()
    {
        base.ResetObject();

        transform.gameObject.SetActive(true);
    }
}
