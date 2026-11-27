using UnityEngine;

public class ResettableMine : ResettableExplodingObject
{
    [SerializeField]
    private GameObject m_RedLight;

    [SerializeField]
    private GameObject m_NeutralLight;

    private float m_FlashTimer = 1f;

    private void Update()
    {
        m_FlashTimer -= Time.deltaTime;

        if (m_FlashTimer < 0)
        {
            m_RedLight.SetActive(!m_RedLight.activeInHierarchy);
            m_NeutralLight.SetActive(!m_NeutralLight.activeInHierarchy);

            m_FlashTimer = 1f;
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.TryGetComponent(out Car _))
        {
            ActivateObject();
        }
    }
}
