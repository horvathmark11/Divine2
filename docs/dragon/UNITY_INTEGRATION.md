# Divine Sárkány Hadúr – Unity implementation

## Current implementation in this branch

- `DivineDragonBoss.cs`: target facing, cooldown-based attacks, fire-cone damage ticks, two sequential front-claw attacks, health and death state.
- `DivineDragonArenaBuilder.cs`: Unity Editor menu command that creates a replaceable arena greybox and a primitive dragon stand-in.
- The builder is intentionally an editor utility; it does not pretend that primitive geometry is the final high-detail dragon.

## Create the test scene

1. Open the Unity project at `client/Divine2Unity`.
2. Wait for script compilation.
3. Select **Divine2 > Build Divine Dragon Arena** from the Unity menu.
4. Save/inspect `Assets/Scenes/DivineDragonArena.unity`.
5. Add a player with a Collider and a `TakeDamage(float)` method, tag it `Player`, and assign the player transform to the boss if auto-discovery is not desired.
6. Set the player's layer in the boss `targetLayers` mask.

## Final dragon asset requirements

The high-detail visual quality shown in the approved in-game concept cannot be achieved by the greybox primitives. The final dragon must be authored and rigged as a real 3D asset (Blender or equivalent) and exported as FBX.

Required skeleton/socket names:
- Root / pelvis / spine / chest / neck / head / jaw
- Left and right wing chains
- Front left/right and rear left/right leg chains
- Tail chain
- MouthSocket, LeftClawSocket, RightClawSocket

Animator trigger names:
- `FireBreath`
- `ClawLeft`
- `ClawRight`
- `Hit`
- `Death`

Animation requirements:
- Idle: breathing, wing membrane movement, tail sway, eye/magma glow.
- FireBreath: head raises, jaw opens, charge-up, continuous breath, recoil.
- ClawLeft / ClawRight: distinct shoulder wind-up, full foreleg swipe, ground impact and recovery.
- Hit and Death.
- Fire VFX should be a cone/stream Particle System or VFX Graph attached to MouthSocket; for mobile, start with Particle System, limit overdraw and particle count.

## Combat/networking notes

This controller is a local gameplay prototype only. In the online MMORPG, the authoritative server must validate boss attack timing, hit results, damage, loot and respawn. Client-side overlap checks must not become the source of truth for multiplayer damage.

## Mobile performance targets

- Use LOD0/LOD1/LOD2 for the dragon and arena props.
- Bake arena lighting where possible; use one key light and low-cost emissive lava.
- Keep fire particles limited and use pooled effects.
- Avoid expensive real-time shadows on every particle.
- Test on Android ARM64, including sustained combat and thermal load.
