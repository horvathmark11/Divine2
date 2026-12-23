// BlinkController (223 isolated Unity test only; NOT in main game Assets).
// Timed automatic blinking via SkinnedMeshRenderer blendshape weights.
// Facehair README recipe: random interval 2.4-5.5 s, close ~70 ms,
// hold closed ~40 ms, open ~140 ms, smoothstep curve, all 4 eyelid
// meshes (Warrior_SzemhejFelso/Also_l/r, shape key "Blink") in sync.
// Unity weight scale 0-100 (100 = Blender 1.0 = fully closed).
using System.Collections.Generic;
using UnityEngine;

public sealed class BlinkController : MonoBehaviour
{
    public float minInterval = 2.4f;
    public float maxInterval = 5.5f;
    public float closeTime = 0.07f;
    public float holdTime = 0.04f;
    public float openTime = 0.14f;
    public float doubleBlinkChance = 0.12f;

    public float Weight { get; private set; }
    public int BlinkMeshCount { get { return targets.Count; } }
    public int BlinkCount { get; private set; }

    struct Target { public SkinnedMeshRenderer smr; public int index; }
    readonly List<Target> targets = new List<Target>();
    System.Random rng = new System.Random(223);
    float timer;          // time until next blink (idle) or phase clock
    int phase;            // 0 idle, 1 closing, 2 hold, 3 opening
    bool queuedDouble;

    public void SetSeed(int seed) { rng = new System.Random(seed); }

    void Awake() { Collect(); ScheduleNext(); }

    public void Collect()
    {
        targets.Clear();
        foreach (var smr in GetComponentsInChildren<SkinnedMeshRenderer>(true))
        {
            if (smr.sharedMesh == null) continue;
            int idx = smr.sharedMesh.GetBlendShapeIndex("Blink");
            if (idx >= 0) targets.Add(new Target { smr = smr, index = idx });
        }
        Apply(0f);
        if (phase == 0 && timer <= 0f) ScheduleNext(); // edit-mode test: Awake may not run
    }

    void ScheduleNext()
    {
        phase = 0;
        timer = minInterval + (float)rng.NextDouble() * (maxInterval - minInterval);
    }

    void Apply(float w)
    {
        Weight = w;
        foreach (var t in targets) t.smr.SetBlendShapeWeight(t.index, w);
    }

    static float Smooth(float t)
    {
        t = Mathf.Clamp01(t);
        return t * t * (3f - 2f * t);
    }

    void Update() { Tick(Time.deltaTime); }

    // Deterministic step (also driven by the batchmode test).
    public void Tick(float dt)
    {
        if (targets.Count == 0) Collect();
        timer -= dt;
        switch (phase)
        {
            case 0:
                Apply(0f);
                if (timer <= 0f) { phase = 1; timer = closeTime; BlinkCount++; }
                break;
            case 1:
                Apply(100f * Smooth(1f - timer / closeTime));
                if (timer <= 0f) { phase = 2; timer = holdTime; Apply(100f); }
                break;
            case 2:
                Apply(100f);
                if (timer <= 0f) { phase = 3; timer = openTime; }
                break;
            default:
                Apply(100f * (1f - Smooth(1f - timer / openTime)));
                if (timer <= 0f)
                {
                    Apply(0f);
                    if (queuedDouble)
                    {
                        queuedDouble = false;
                        phase = 0; timer = 0.18f;
                    }
                    else
                    {
                        queuedDouble = rng.NextDouble() < doubleBlinkChance;
                        ScheduleNext();
                    }
                }
                break;
        }
    }
}
