# Goose AI – tesztjelentés (Divine2)

Dátum: 2026-12-23. Kizárólag ingyenes eszközök szabálya betartva:
nincs fizetős API, előfizetés, hitelkártyás próba vagy automatikus
fizetés; költség nem keletkezett. Helyi Qwen modell használva,
Google-fiók bejelentkezés nem történt.

## Telepítés és biztonság
- Hivatalos forrás: github.com/aaif-goose/goose (Apache-2.0),
  telepítő: releases/download/stable/download_cli.sh
- A szkriptet futtatás előtt letöltöttem és átolvastam
  (SHA-256: 8cd4cf2cbffe417c9f81e8d2bc9d0b0ea86023805ea5d129291ec9e057d060cc).
  Csak a github.com/aaif-goose/goose release-ről tölt le
  (goose-x86_64-unknown-linux-gnu.tar.bz2), sudo-t nem használ.
  Megjegyzés: a szkript NEM ellenőriz checksumot a letöltött
  binárison – ez biztonsági hiányosság.
- Telepítés: CONFIGURE=false,
  GOOSE_BIN_DIR=~/workspace/tools/goose/bin (csak workspace).
- Eredmény: goose 1.64.0, bináris 204 MB. Telepítve van: IGEN.

## Modell
- Helyi Qwen2.5-3B (qwen2.5-3b) llama-server OpenAI-kompatibilis
  API-n, 127.0.0.1:18080, kontextus 16384. Második modell nem
  töltődött be (RAM 7,8 GiB, teszt alatt ~1,3 GiB elérhető).
- A Qwen API önmagában válaszolt magyarul, de lassan
  (generálás ~0,54 token/s terhelt CPU-n).

## Tényleges tesztek
1. Egyszerű kérdés Goose-on keresztül
   (`goose run --no-session --no-profile --max-turns 2`):
   kb. 250 s után válasz érkezett, de értelmetlen:
   „Nem, érvénytelen kérés, nem tudok Qwen használatát.”
   Első próbálkozás 240 s timeouttal válasz nélkül zárult.
2. Unity C# kódellenőrzés (HarcosController részlet, max 3 hiba):
   280 s timeout, kimenet nem érkezett (EXIT 124). SIKERTELEN.
3. Párhuzamos feladat: a CLI támogat sub-recipe-t és ütemezést
   (schedule), de a helyi 3B modell sebességével párhuzamos
   tényleges munka ezen a gépen nem bizonyított; nem is futtattam
   párhuzamosan az OpenCode/Kilo fájljain.

## Következtetés
A Goose telepíthető és a helyi Qwen API-hoz csatlakoztatható,
de a 3B modell + 7,8 GiB RAM mellett túl lassú és gyenge
minőségű a Divine2 programozói munkára. Bizonyított sikeres
teszt nincs, ezért új AI-munkatársnak egyelőre NEM vesszük fel.
Újrapróbálás erősebb helyi modellel vagy szabadabb gépen érdemes.

Main ág nem módosult; ez a jelentés külön goose-review branch-en van.

## Munkába állás tulajdonosi döntéssel (2026-12-23 este)
Márk tulajdonosi döntése: Goose átengedve a teszten, álljon munkába
külön goose-review branch-en, a timeoutos első teszt ellenére.

### 1. Kis Unity C# ellenőrző feladat (egyedül a helyi szerveren)
- Parancs: goose run --no-session --no-profile --max-turns 2,
  helyi Qwen2.5-3B, 127.0.0.1:18080, költség 0.
- Eredmény: 420 s timeout (EXIT 124). Részleges, gyenge kimenet
  érkezett (speed változó említése), kész válasz nem.
- Megjegyzés: futás közben runtime újraindulás miatt a
  llama-server leállt, újraindítottam ugyanazzal a modellel.

### 2. Nagyobb feladat: szörny/küldetés adatstruktúra
- Feladat: MonsterDefinition és QuestDefinition üres váz
  mezőjavaslata (szörny: id, név, szint, HP, támadás, védelem,
  EXP, yang, drop, térkép, agresszív, csillagos; küldetés: id,
  cím, leírás, szintfeltétel, cél, jutalom, ismételhető),
  C# mezőnevek/típusok + 3 ellenőrzési szabály.
- Eredmény: 600 s timeout (EXIT 124), csak fél mondat kimenet:
  „A kért feladatot megvalósítani érdemes a MonsterDefinition és
  QuestDefinition osztályokon kívül ismertetett mezőket használni.
  Ebben az esetben a mező…” – használható javaslat nem érkezett.

### Használható javaslat (nem Goose-generált, Ultron összeállítása)
MonsterDefinition: string Id, string Name, int Level (1–100),
int MaxHp, int Attack, int Defense, int ExpReward, int YangMin,
int YangMax, string MapId, bool IsAggressive, bool IsElite (★),
List<DropEntry> Drops { string ItemId; float Chance; int MinCount;
int MaxCount; }.
QuestDefinition: string Id, string Title, string Description,
int RequiredLevel, string TargetMonsterId, int TargetCount,
int RewardExp, int RewardYang, string RewardItemId,
bool IsRepeatable.
Ellenőrzési szabályok: 1) Level 1–100 közé szorítva, HP/Attack/
Defense nem negatív. 2) Drop Chance 0–1, YangMin <= YangMax.
3) TargetCount > 0, RequiredLevel 1–100, TargetMonsterId létező
szörnyre mutat.

### Következtetés
Goose munkába állt külön branch-en tulajdonosi döntéssel, de a
helyi 3B modellel továbbra is timeoutol: kész, használható
kimenetet nem adott. Költség nem keletkezett, fizetős/Google
bejelentkezés nem történt, main ág nem módosult. Goose feladatai
egyelőre kis, rövid promptos ellenőrzések legyenek, hosszú
generálást ne várjunk tőle ezen a gépen.
