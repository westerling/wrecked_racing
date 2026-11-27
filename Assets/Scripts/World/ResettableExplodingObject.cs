using UnityEngine;

public class ResettableExplodingObject : ResettableObject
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


    protected override void ResetObject()
    {
        base.ResetObject();

        transform.gameObject.SetActive(true);
    }

    public void ActivateObject()
    {
        ExplosionHelper.Explode(transform, m_MaxDamage, m_Radius, m_Power, m_UpwardsModifier);
        SoundFxManager.Current.PlaySoundClip(m_ExplosionSound, transform);

        transform.gameObject.SetActive(false);
    }
}
