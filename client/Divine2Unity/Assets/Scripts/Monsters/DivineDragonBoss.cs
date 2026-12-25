using System.Collections;
using UnityEngine;

/// <summary>
/// Divine Sárkány Hadúr boss controller.
/// Replace the generated placeholder visuals with the final rigged dragon model.
/// Animator triggers expected: FireBreath, ClawLeft, ClawRight, Hit, Death.
/// </summary>
[DisallowMultipleComponent]
public sealed class DivineDragonBoss : MonoBehaviour
{
    [Header("Target and combat")]
    [SerializeField] private Transform target;
    [SerializeField, Min(1f)] private float maxHealth = 250000f;
    [SerializeField, Min(1f)] private float fireDamage = 2800f;
    [SerializeField, Min(1f)] private float clawDamage = 3600f;
    [SerializeField, Min(1f)] private float fireRange = 24f;
    [SerializeField, Min(1f)] private float clawRange = 7f;
    [SerializeField, Min(0.1f)] private float attackCooldown = 5f;
    [SerializeField, Min(0.1f)] private float attackWindup = 1.15f;
    [SerializeField, Min(0.1f)] private float attackRecovery = 1.4f;

    [Header("Dragon rig sockets")]
    [SerializeField] private Transform mouthSocket;
    [SerializeField] private Transform leftClawSocket;
    [SerializeField] private Transform rightClawSocket;
    [SerializeField] private Animator animator;

    [Header("Fire breath")]
    [SerializeField] private ParticleSystem fireBreathParticles;
    [SerializeField, Min(1f)] private float fireConeLength = 24f;
    [SerializeField, Range(5f, 90f)] private float fireConeAngle = 42f;
    [SerializeField] private LayerMask targetLayers = ~0;

    [Header("Movement")]
    [SerializeField, Min(0f)] private float turnSpeed = 100f;
    [SerializeField] private bool faceTarget = true;

    private float health;
    private float nextAttackTime;
    private bool attacking;
    private bool dead;

    public float Health => health;
    public float MaxHealth => maxHealth;
    public bool IsDead => dead;

    private void Awake()
    {
        health = maxHealth;
        if (animator == null) animator = GetComponentInChildren<Animator>();
        if (target == null)
        {
            GameObject player = GameObject.FindGameObjectWithTag("Player");
            if (player != null) target = player.transform;
        }
        if (fireBreathParticles == null) fireBreathParticles = CreateFallbackFireVfx();
    }

    private void Update()
    {
        if (dead || target == null) return;

        if (faceTarget)
        {
            Vector3 flat = target.position - transform.position;
            flat.y = 0f;
            if (flat.sqrMagnitude > 0.01f)
            {
                Quaternion desired = Quaternion.LookRotation(flat.normalized, Vector3.up);
                transform.rotation = Quaternion.RotateTowards(transform.rotation, desired, turnSpeed * Time.deltaTime);
            }
        }

        if (!attacking && Time.time >= nextAttackTime)
        {
            float distance = Vector3.Distance(transform.position, target.position);
            if (distance <= fireRange)
                StartCoroutine(distance <= clawRange ? ClawCombo() : FireBreath());
        }
    }

    private ParticleSystem CreateFallbackFireVfx()
    {
        Transform socket = mouthSocket != null ? mouthSocket : transform;
        var go = new GameObject("DivineDragon_FireBreathVFX");
        go.transform.SetParent(socket, false);
        go.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
        var ps = go.AddComponent<ParticleSystem>();
        var main = ps.main;
        main.loop = true;
        main.playOnAwake = false;
        main.startLifetime = new ParticleSystem.MinMaxCurve(0.35f, 0.8f);
        main.startSpeed = new ParticleSystem.MinMaxCurve(12f, 22f);
        main.startSize = new ParticleSystem.MinMaxCurve(0.6f, 1.8f);
        main.startColor = new ParticleSystem.MinMaxGradient(
            new Color(1f, 0.95f, 0.25f), new Color(1f, 0.12f, 0.015f));
        main.maxParticles = 280;
        var emission = ps.emission;
        emission.rateOverTime = 110f;
        var shape = ps.shape;
        shape.shapeType = ParticleSystemShapeType.Cone;
        shape.angle = 12f;
        shape.radius = 0.7f;
        var fade = ps.colorOverLifetime;
        fade.enabled = true;
        Gradient gradient = new Gradient();
        gradient.SetKeys(
            new[] { new GradientColorKey(Color.yellow, 0f), new GradientColorKey(Color.red, 1f) },
            new[] { new GradientAlphaKey(0.9f, 0f), new GradientAlphaKey(0f, 1f) });
        fade.color = gradient;
        return ps;
    }

    public void SetTarget(Transform newTarget) => target = newTarget;

    public void TakeDamage(float amount)
    {
        if (dead || amount <= 0f) return;
        health = Mathf.Max(0f, health - amount);
        if (animator != null) animator.SetTrigger("Hit");
        if (health <= 0f) StartCoroutine(Die());
    }

    private IEnumerator FireBreath()
    {
        attacking = true;
        nextAttackTime = Time.time + attackCooldown;
        if (animator != null) animator.SetTrigger("FireBreath");
        yield return new WaitForSeconds(attackWindup);

        if (fireBreathParticles != null) fireBreathParticles.Play(true);
        float duration = 2.2f;
        float tick = 0.25f;
        float elapsed = 0f;
        while (elapsed < duration && !dead)
        {
            ApplyFireConeDamage();
            yield return new WaitForSeconds(tick);
            elapsed += tick;
        }
        if (fireBreathParticles != null) fireBreathParticles.Stop(true, ParticleSystemStopBehavior.StopEmitting);
        yield return new WaitForSeconds(attackRecovery);
        attacking = false;
    }

    private void ApplyFireConeDamage()
    {
        Transform origin = mouthSocket != null ? mouthSocket : transform;
        Vector3 direction = origin.forward;
        Collider[] hits = Physics.OverlapSphere(origin.position, fireConeLength, targetLayers, QueryTriggerInteraction.Ignore);
        foreach (Collider hit in hits)
        {
            if (hit.transform == transform || hit.transform.IsChildOf(transform)) continue;
            Vector3 toHit = hit.bounds.center - origin.position;
            float distance = toHit.magnitude;
            if (distance < 0.1f || distance > fireConeLength) continue;
            if (Vector3.Angle(direction, toHit) > fireConeAngle * 0.5f) continue;
            hit.gameObject.SendMessage("TakeDamage", fireDamage * 0.25f, SendMessageOptions.DontRequireReceiver);
        }
    }

    private IEnumerator ClawCombo()
    {
        attacking = true;
        nextAttackTime = Time.time + attackCooldown;
        yield return new WaitForSeconds(0.25f);

        if (animator != null) animator.SetTrigger("ClawLeft");
        yield return new WaitForSeconds(attackWindup * 0.5f);
        ApplyClawHit(leftClawSocket);
        yield return new WaitForSeconds(0.45f);

        if (dead) yield break;
        if (animator != null) animator.SetTrigger("ClawRight");
        yield return new WaitForSeconds(attackWindup * 0.5f);
        ApplyClawHit(rightClawSocket);
        yield return new WaitForSeconds(attackRecovery);
        attacking = false;
    }

    private void ApplyClawHit(Transform socket)
    {
        Vector3 center = socket != null ? socket.position : transform.position + transform.forward * 3f + Vector3.up;
        Vector3 halfExtents = new Vector3(3.2f, 2.2f, 3.8f);
        Collider[] hits = Physics.OverlapBox(center, halfExtents, transform.rotation, targetLayers, QueryTriggerInteraction.Ignore);
        foreach (Collider hit in hits)
        {
            if (hit.transform == transform || hit.transform.IsChildOf(transform)) continue;
            hit.gameObject.SendMessage("TakeDamage", clawDamage, SendMessageOptions.DontRequireReceiver);
        }
    }

    private IEnumerator Die()
    {
        dead = true;
        attacking = false;
        if (fireBreathParticles != null) fireBreathParticles.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        if (animator != null) animator.SetTrigger("Death");
        yield return new WaitForSeconds(5f);
        // Keep the corpse in the world; the server should own respawn and loot.
        enabled = false;
    }

#if UNITY_EDITOR
    private void OnDrawGizmosSelected()
    {
        Transform origin = mouthSocket != null ? mouthSocket : transform;
        Gizmos.color = new Color(1f, 0.25f, 0.05f, 0.25f);
        Gizmos.DrawWireSphere(origin.position, fireConeLength);
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireCube(transform.position + transform.forward * 3f + Vector3.up, new Vector3(6.4f, 4.4f, 7.6f));
    }
#endif
}
