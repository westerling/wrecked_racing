using UnityEngine;

public static class ExplosionHelper
{
    public static void Explode(Transform transformOrigin, float damage, float radius, float explosionForce, float upwardsModifier)
    {
        var explosionOrigin = transformOrigin.position;
        var colliders = Physics.OverlapSphere(explosionOrigin, radius);
        var pooledObject = FxPool.Current.GetPooledObjectOfType(ParticleType.Explosion_m);

        if (pooledObject != null)
        {
            pooledObject.transform.position = explosionOrigin;
            pooledObject.SetActive(true);
        }

        foreach (var hit in colliders)
        {
            if (hit.TryGetComponent(out IExploding exploding))
            {
                if (hit.gameObject.transform == transformOrigin)
                {
                    continue;
                }

                exploding.Explode(0.1f, 0.3f);
            }

            if (hit.TryGetComponent(out Health health))
            {
                var distance = Vector3.Distance(explosionOrigin, hit.transform.position);

                health.Damage(damage, radius, distance);
            }

            if (hit.TryGetComponent(out Rigidbody rigidBody))
            {
                rigidBody.AddExplosionForce(explosionForce, explosionOrigin, radius, upwardsModifier, ForceMode.Impulse);

                var randomTorque = new Vector3(
                    Random.Range(-200f, 200f),
                    Random.Range(-500f, 500f),
                    Random.Range(-200f, 200f));

                rigidBody.AddTorque(randomTorque);
            }
        }
    }
}
