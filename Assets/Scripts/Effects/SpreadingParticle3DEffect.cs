using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
public class SpreadingParticle3DEffect : Effect
{
    public GameObject spreadingParticlePrefab;
    public int particleCount = 30;
    public float particleFlyingSpeed = 1;
    private float lifeTimer;
    private List<GameObject> fragments = new List<GameObject>();
    private void Update()
    {
        lifeTimer += Time.deltaTime;
        foreach (var fragment in fragments)
        {
            fragment.transform.Translate(fragment.transform.rotation * Vector3.forward * Time.deltaTime * (particleFlyingSpeed * (lifeTime - lifeTimer)));
        }
    }
    private void cleanAllParticle()
    {
        for (int i = fragments.Count - 1; i >= 0; i--)
        {
            Destroy(fragments[i]);
        }
    }
    public override void Start()
    {
        for (int i = 0; i < particleCount; i++)
        {
            var p = Instantiate(spreadingParticlePrefab, transform.position, Random.rotation,transform);
            p.transform.localScale *= Random.Range(0.7f, 1.5f);
            fragments.Add(p);
            p.transform.DOScale(0, lifeTime - 1);
        }

        DOVirtual.DelayedCall(lifeTime, () =>
        {
            cleanAllParticle();
            Destroy(gameObject);
        });
    }
}
