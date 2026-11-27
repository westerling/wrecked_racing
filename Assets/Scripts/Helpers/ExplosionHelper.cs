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
            if (hit.TryGetComponent(out Rigidbody hitRigidBody))
            {
                hitRigidBody.AddExplosionForce(explosionForce, explosionOrigin, radius, upwardsModifier);

                var randomTorque = new Vector3(
                    Random.Range(-200f, 200f),
                    Random.Range(-500f, 500f),
                    Random.Range(-200f, 200f));

                hitRigidBody.AddTorque(randomTorque);
            }

            if (hit.TryGetComponent(out Health health))
            {
                var distance = Vector3.Distance(explosionOrigin, hit.transform.position);

                health.Damage(damage, radius, distance);
            }

            if (hit.TryGetComponent(out ResettableExplodingObject explodingObject))
            {
                if (explodingObject.transform == transformOrigin)
                {
                    return;
                }

                explodingObject.ActivateObject();
            }
        }
    }
}
