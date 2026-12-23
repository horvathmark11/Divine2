# Divine2 Harcos 223 FINAL — ACCEPTANCE CHECKLIST

Csendes belső csomag: Márknak semmi nem ment, fő játék `Assets` nem
módosult, integráció/Android teszt nem történt. Minden pontnál
bizonyíték-hivatkozás (fájl/kép/teszt). **A vizuális minőséget Márk
hagyja jóvá; a csomag nem videószintű** (hiányok a végén és a
README-ben).

## Arc / haj (facehair ág egyesítve)

- [x] Loop-normal diszkontinuitás 15,75° → **8,92°**, p90 61,99° →
  **35,76°** merge után újrafuttatva — `reports/normals_lod0.log`,
  `reports/normals_lod1.log` (15,86° → 8,92°, 5 566 pár, mindkét LOD),
  eszköz `tools/normals223.py -- save` + `tools/export223.py`.
- [x] Hajszélesség **0,1777 m**, lapos tető, fül szabadabb, korona-
  kártya rögösség csökkent — facehair ág mérései a final geometrián
  hash-assertelve (`reports/final223_lod{0,1}.json`: 11 facehair mesh
  pos-hash == facehair ág), kép: `renders/compare_222_vs_223_face.png`,
  `renders/compare_222_vs_223_front.png`.
- [x] Szemöldök rövidebb (tip x 0,0487 m), szemnyílás 5,7 mm, fakóbb
  ajak, Bor 0,80/0,09/0,07 — `reports/final223_lod0.json` (bor_final),
  Unity gloss 0,20 / bump 0,07 assert `reports/verify223.json`
  (borNormalFail 0). Őszintén: szemöldök közelben alpha-szakadozott
  (`compare_222_vs_223_face.png` szemrevételezve).

## Test / ruha / tetoválás (body ág egyesítve)

- [x] Váll-zóna **0,8151 m** assertelve — `reports/final223_lod0.json`
  (`shoulder_zone_1.41_1.50_m`), build-log `reports/build_lod0.log`.
- [x] Tetoválás bal **17 100 px** LOD0 / 17 085 LOD1, **jobb 0 px**,
  védő alatt 0 px — `reports/tattoo_assert_lod{0,1}.json`,
  `tools/tattoo_assert223.py` exit 0; kép:
  `renders/compare_222_vs_223_front.png` (csak bal kar).
- [x] Ruha-textúrák 1024², tank rough 0,93 / Unity gloss 0,07 +
  tank_normal bump 0,35 — `WARRIOR/textures/`, `reports/verify223.json`
  (trikoNormalFail 0), skin-merge átfedés 0 px:
  `reports/skin_merge.json`.

## Animáció (anim ág egyesítve)

- [x] Mind a 9 akció hash-pontosan az anim ágé —
  `reports/final223_lod{0,1}.json` (`action_hashes_eq_anim`),
  forrás-dumpok `reports/source_*_lod{0,1}.json`.
- [x] Drift 222-höz: Walk ball 13,9/15,2 → **12,8/13,0 mm**, Run
  41,6/38,1 → **11,9/11,5 mm**; korreláció −0,941/−0,950;
  KardAura hónalj 1,921 — anim ág mérései, akció-hash azonosság
  miatt érvényesek a finalra; GIF: `renders/warrior223_mozgas.gif`.
- [x] Idle kéz-sáv bal −0,410…−0,389 / jobb 0,378…0,419 m —
  `reports/probe_final_lod{0,1}.json`, `reports/final223_lod0.json`.
- [x] Talaj: **0 kocka −1 cm alatt mind a 9 akcióban** mindkét LOD-on,
  Die −4,5/−4,8 mm, Idle −1,1…−0,5 mm (két ág süllyesztése
  összeadódik, +1 mm offset mérlegelendő) —
  `reports/probe_final_lod{0,1}.json`, Unity
  `reports/verify223.json` (`groundAllClips`, below1cm=0 minden klip).
- [x] Loop-zárás pontosan 0 (Idle/Walk/Run/Attack/Hit/KardAura/
  Kardforgatag) — `reports/probe_final_lod{0,1}.json`.

## Verify (Blender visszaimport)

- [x] **6/6** blend/fbx/glb × LOD0/LOD1, mind exit 0: 53 csont,
  9 akció, 27 mesh, LOD0 **17 941 tri ≤ 18 000**, LOD1 9 085/9 084,
  proto/vért/fegyver 0, max befolyás 4, ellenoldali súly 0,
  Blink 4 mesh — `reports/verify_report.jsonl`,
  `reports/verify_{blend,fbx,glb}_lod{0,1}.log`.
- [x] GLB alpha MASK 0,30 doubleSided (Szemoldok/HajOldal/HajKorona),
  9 animáció × 159 csatorna, 4 Blink morph, Bor normal scale 0,07 —
  `reports/glb_alpha.json`, `tools/glb_alpha223.py` exit 0.
- [x] `.fbm/` ×2 byte-azonos a `textures/` megfelelőivel (cmp, 0
  eltérés); SHA-256 `reports/sha256.txt`, `sha256sum -c` OK (29 fájl).

## Unity izolált teszt

- [x] RunAll / Verify / Render **exit 0, errors=0** —
  `unity_test/runall223.log`, `verify223.log`, `render223.log`;
  licenc csendes (broker ensure + activate --personal + status:
  Unity Personal Assigned), koppintás/jelszó nélkül.
- [x] Animator Idle → Attack (0,1333 s) → Idle (0,8667 s),
  returnedToIdle=true — `reports/verify223.json` (`animatorPlayback`).
- [x] Alpha/Cull pixel-proof mindhárom anyagon alphaOk+cullOk=true,
  magenta 26 képen összes **0** — `reports/render223_proof.json`.
- [x] BakeMesh 37 póz / 525 437 vertex, **NaN/Inf 0**; sebesség
  Walk **1,6044 m/s**, Run **4,5889 m/s** — `reports/verify223.json`.
- [x] Anyag-assertek: Bor gloss 0,20/bump 0,07, Triko gloss 0,07/bump
  0,35, haj gloss 0,12, materialAssertFail 0, errorShader 0 —
  `reports/verify223.json`.

## Pislogás (BlinkController)

- [x] `unity_test/Assets/BlinkController.cs` (csak izolált projekt,
  fő projektbe nem került): időköz 2,4–5,5 s, zárás 70 ms, tartás
  40 ms, nyitás 140 ms, smoothstep, 4 szemhéj-mesh szinkronban,
  súly 0–100 név alapján keresett Blink-indexen.
- [x] Automatikus batchmode teszt exit 0: 4 mesh, 14 s szimuláció,
  **3 pislogás-csúcs, max súly 100, vég-súly 0, szinkron-eltérés 0**,
  840 mintavételezett súly idősora — `reports/blink_test.json`,
  `unity_test/blink223.log` (`[CHAR223-BLINK] DONE errors=0`).

## Bizonyíték-képek és GIF

- [x] 222 vs 223 azonos kamera/fény/pozíció, szemrevételezve:
  `renders/compare_222_vs_223_front.png` (teljes alak),
  `renders/compare_222_vs_223_face.png` (arc közeli),
  `renders/compare_222_vs_223_idle.png` (idle).
- [x] GIF Walk 1–24 + Run 1–20 + Attack 1–19 (csúcs f10–11):
  `renders/warrior223_mozgas.gif` — **63 kocka, 480×540, 6,5 MB**,
  kockák `renders/gif_frames/f000–f062.png`, log
  `reports/render_gif.log` (GIFDONE 63).

## ZIP

- [x] `Divine2_Warrior_223.zip`: blend+fbx+glb (LOD0+LOD1) + `.fbm/`
  ×2 + textúrák (23) + összehasonlító képek + GIF + README +
  ACCEPTANCE_CHECKLIST; ZIP SHA-256 + `unzip -l`:
  `reports/zip_info.txt`. GitHub branch/PR és link-feltöltés: szülő.

## Őszinte hiányok

- [ ] **Nem videószintű**: arc lowpoly (árnyalás javult, fazetta
  ~19,95° maradt), ajak festett, szemöldök alpha-kártya közelben
  szakadozott, haj héj+kártya szálgeometria nélkül, nyak/váll
  sötét szilánk-peremek, tetoválás eljárással rajzolt, tank/övlemez/
  Salov/alkarvédő közelről egyszerű, mozgás FK-only IK nélkül,
  drift/hónalj csökkent de maradt, stance ~1 mm talaj alatt.
- [ ] Fő játékba integráció, eszköz/Android teszt, shader-stripping
  build-ellenőrzés, játékbeli blendelt mozgás- és pislogás-ellenőrzés
  **nem történt** — beépítési recept a README-ben.
- [ ] A vizuális minőséget **Márk hagyja jóvá**; köztes kép/verzió
  neki nem ment.
