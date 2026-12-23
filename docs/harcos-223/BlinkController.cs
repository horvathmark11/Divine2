// BlinkController (223 isolated Unity test only; NOT in main game Assets).
// Timed automatic blinking via SkinnedMeshRenderer blendshape weights.
// Unity weight scale 0-100 (100 = fully closed).
using System.Collections.Generic;
using UnityEngine;

public sealed class BlinkController : MonoBehaviour
{
    public float minInterval = 2.4f;
    public float maxInterval = 5.5f;
    public float closeTime = 0.07f;
    public float holdTime = 0.04f;
    public float openTime = 0.14f;
    [Range(0f, 1f)] public float doubleBlinkChance = 0.12f;
    public float doubleBlinkGap = 0.18f;

    public float Weight { get; private set; }
    public int BlinkMeshCount { get { return targets.Count; } }
    public int BlinkCount { get; private set; }

    struct Target { public SkinnedMeshRenderer smr; public int index; }
    readonly List<Target> targets = new List<Target>();
    System.Random rng = new System.Random(223);
    float timer;
    int phase; // 0 idle, 1 closing, 2 hold, 3 opening
    bool doubleBlinkQueued;
    bool executingSecondBlink;

    public void SetSeed(int seed) { rng = new System.Random(seed); }

    void Awake()
    {
        Collect();
        ScheduleNext();
    }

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
        if (phase == 0 && timer <= 0f) ScheduleNext();
    }

    void ScheduleNext()
    {
        phase = 0;
        timer = Mathf.Max(0.01f, minInterval) +
            (float)rng.NextDouble() * Mathf.Max(0f, maxInterval - minInterval);
        doubleBlinkQueued = false;
        executingSecondBlink = false;
    }

    void Apply(float w)
    {
        Weight = Mathf.Clamp(w, 0f, 100f);
        foreach (var t in targets) t.smr.SetBlendShapeWeight(t.index, Weight);
    }

    static float Smooth(float t)
    {
        t = Mathf.Clamp01(t);
        return t * t * (3f - 2f * t);
    }

    void Update() { Tick(Time.deltaTime); }

    // Deterministic step, also suitable for a batchmode test.
    public void Tick(float dt)
    {
        if (targets.Count == 0) Collect();
        if (targets.Count == 0) return;

        timer -= Mathf.Max(0f, dt);
        switch (phase)
        {
            case 0:
                Apply(0f);
                if (timer <= 0f)
                {
                    executingSecondBlink = doubleBlinkQueued;
                    doubleBlinkQueued = false;
                    phase = 1;
                    timer = Mathf.Max(0.001f, closeTime);
                    BlinkCount++;
                }
                break;

            case 1:
                Apply(100f * Smooth(1f - timer / Mathf.Max(0.001f, closeTime)));
                if (timer <= 0f)
                {
                    phase = 2;
                    timer = Mathf.Max(0f, holdTime);
                    Apply(100f);
                }
                break;

            case 2:
                Apply(100f);
                if (timer <= 0f)
                {
                    phase = 3;
                    timer = Mathf.Max(0.001f, openTime);
                }
                break;

            default:
                Apply(100f * (1f - Smooth(1f - timer / Mathf.Max(0.001f, openTime))));
                if (timer <= 0f)
                {
                    Apply(0f);
                    if (executingSecondBlink)
                    {
                        // The queued second blink has completed; resume normal timing.
                        ScheduleNext();
                    }
                    else if (rng.NextDouble() < Mathf.Clamp01(doubleBlinkChance))
                    {
                        // Queue the second blink shortly after the first one,
                        // not after another full random idle interval.
                        doubleBlinkQueued = true;
                        phase = 0;
                        timer = Mathf.Max(0.01f, doubleBlinkGap);
                    }
                    else
                    {
                        ScheduleNext();
                    }
                }
                break;
        }
    }
}
