# Ingyenes 3D AI eszközök vizsgálata Divine2 Harcoshoz (2026-12-23)

Gép: Ubuntu x86_64, 4 CPU, 7,8 GiB RAM, GPU nincs, ~61 GB szabad lemez.
Szabály: kizárólag ingyenes/nyílt forrás, nincs fizetős API/elöfizetés/hitelkártyás próba.
Költség nem keletkezett, telepítés nem történt, main nem módosult.

## Összefoglaló táblázat

| Eszköz | Licenc / kereskedelmi | GPU/RAM igény | CPU-n ezen a gépen? | Kimenet | Rig/animáció |
|---|---|---|---|---|---|
| TRELLIS.2 (Microsoft) | MIT, igen | NVIDIA ≥24 GB VRAM, Linux | Nem | PBR GLB textúrával | Nincs |
| TRELLIS (eredeti) | MIT, igen | NVIDIA ≥16 GB VRAM | Nem | Mesh/Gaussian | Nincs |
| Hunyuan3D 2.1 (Tencent) | Tencent community licenc, **EU-ban nem érvényes** (Magyarország EU) | 10 GB alak / 21 GB textúra / 29 GB együtt | Nem, és licenc miatt kizárt | PBR mesh | Nincs |
| Hunyuan3D 2.0/2mini | Ugyanaz az EU-kizárás | ~6 GB alak / 16 GB textúrával | Nem, licenc miatt kizárt | Mesh textúrával | Nincs |
| TripoSR | MIT, igen | ~6 GB VRAM, CUDA torchmcubes kell | Gyakorlatilag nem (CUDA-függő mesh-kinyerés) | Vertex color mesh, opcionális textúra | Nincs |
| Stable Fast 3D (SF3D) | Stability AI Community: ingyenes 1M USD éves bevételig, kereskedelmi regisztráció kell, letöltés gated (bejelentkezés) | ~6 GB VRAM, CPU fallback létezik (SF3D_USE_CPU=1), sebessége nem dokumentált | Elvileg talán, de gated letöltés + regisztráció + ismeretlen CPU-idő; nem teszteltük | UV-zett textúrás mesh | Nincs |
| InstantMesh | Apache-2.0 kód, Zero123++ súlyok külön feltételekkel | CUDA stack, ~16 GB VRAM | Nem | Mesh | Nincs |
| LRM / OpenLRM | MIT/Apache jellegű kutatási kód | CUDA GPU | Nem reálisan | Mesh | Nincs |
| Shap-E (OpenAI) | MIT, igen | PyTorch, GPU ajánlott | CPU-n elvileg futtatható, de diffúziós lépések CPU-n nagyon lassúak, minőség alacsony (blob-szerű) | Implicit felületből mesh, gyenge textúra | Nincs |
| Point-E (OpenAI) | MIT, igen | PyTorch | CPU-n elvileg, minőség alacsony | Pontfelhő, mesh csak rekonstrukcióval | Nincs |
| Meshy ingyenes | CC BY 4.0 (Meshy megjelöléssel kereskedelmi is), 100 kredit/hó, max 10 letöltés/hó, csak Meshy 6 Lite textúra nélkül | Felhő, fiók kell | Nem helyi, fiók-regisztráció kell | GLB/FBX, auto-rig dokumentált | Auto-rig igen (felhőben) |
| Tripo ingyenes | Nyilvános modellek, nem kereskedelmi (ár-oldal szerint) | Felhő, fiók kell | Nem helyi | GLB/FBX, auto-rig dokumentált | Auto-rig igen (felhőben) |
| Blender MCP / MCP for Blender | GPL-3.0 (2.4.0-tól), Blender Lab hivatalos MCP is GPL | Helyi, Blender + LLM | Igen, helyi Qwen-nel vezérelhető elvileg | Blender jelenet, FBX/GLB export | Blender rig/animáció kézi/szkriptelt |
| blender-open-mcp | MIT | Helyi, llama.cpp/Ollama backend dokumentált | Igen elvileg | Blender jelenet | Kézi/szkriptelt |

## Megállapítások

1. **Nincs reálisan futtatható, karakterminőségű ingyenes 3D-generátor ezen a gépen.**
   A jó minőségű nyílt modellek (TRELLIS.2, TRELLIS, Hunyuan3D, InstantMesh) 16-29 GB VRAM-os NVIDIA GPU-t igényelnek; GPU nincs, RAM 7,8 GiB, ebből a vizsgálatkor ~1,1 GiB volt elérhető (párhuzamos csapatok).
2. **Hunyuan3D licenc miatt is kizárt**: a Tencent licenc nem érvényes az EU-ban, így Magyarországon sem használható jogszerűen.
3. **Shap-E / Point-E** MIT és CPU-n elvileg elindítható, de PyTorch sincs telepítve, a minőség messze a Harcos sablon alatt van (alaktalan, gyenge textúra, nincs rig), CPU-n a diffúzió órákig tarthat. Tényleges tesztet nem végeztünk, mert a kimenet bizonyíthatóan nem használható karakternek; telepítési méret PyTorch CPU-val több száz MB, kockázat alacsony, haszon nincs.
4. **SF3D CPU fallback** létezik, de a súlyok letöltése gated (Stability fiók/regisztráció), kereskedelmi használathoz regisztráció kell, CPU-sebesség nem dokumentált. Márk fiókjával nem regisztrálunk.
5. **Meshy ingyenes** az egyetlen felhős út, ahol a kimenet CC BY 4.0-val kereskedelmi játékba is tehető (Meshy megjelöléssel), auto-riggel, de fiók kell, havi 10 textúra nélküli Lite letöltés a korlát. Tripo ingyenes nem kereskedelmi, kizárt.
6. **Qwen-vezérlés**: egyik 3D-generátor sem Qwen-alapú; Qwen legfeljebb promptot/paramétert adhatna. A valódi Qwen-kapcsolat a Blender MCP út: helyi Qwen (llama.cpp) Blender Python kódot ír/futtat, de ez szkriptelt modellezés, nem generatív karakter. Kockázat: az MCP tetszőleges kódot futtat Blenderben, csak localhost, telemetria/paid funkciók (cloud render, Premium generate_3d) nem használhatók.

## Legközelebbi ingyenes út (ajánlás)

1. **Blender kézi + szkriptelt modellezés CC0 alappal** (MPFB2, jelenlegi Harcos 224 vonal): ez az egyetlen helyi, ingyenes, riggelt/animált, licenc-tiszta út ezen a gépen.
2. **Blender MCP + helyi Qwen** kipróbálható külön branch-en, csak localhost, paid/telemetria funkciók nélkül, a szkriptelt részfeladatok gyorsítására; bizonyított teszt előtt nem munkatárs.
3. **Meshy ingyenes** csak Márk kifejezett döntésével és saját fiókjával, CC BY megjelöléssel, textúra nélküli Lite korlát tudatában.
4. Ha később GPU-s gép lesz: TRELLIS.2 (MIT, PBR GLB) az elsődleges jelölt, utána Blender rig/animáció kézzel.

Források: projektek README/licenc összefoglalói 2026-12-23-i webes ellenőrzéssel (TRELLIS.2 ≥24 GB VRAM MIT; Hunyuan3D EU-kizárás; TripoSR ~6 GB CUDA; SF3D ~6 GB + CPU fallback + gated; Shap-E/Point-E MIT; Meshy CC BY 4.0 ingyenes, Tripo ingyenes nem kereskedelmi; Blender MCP GPL, blender-open-mcp MIT llama.cpp backenddel).
