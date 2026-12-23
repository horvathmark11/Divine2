# Divine2 – Harcos karakter: első megvalósítási specifikáció

**Mérföldkő:** WARRIOR-01 – importálható, Androidon tesztelhető Harcos prototípus  
**Motor:** Unity 6.3 LTS  
**Célplatform:** Android (első teszt: ARM64)  
**Eszközlánc:** Blender → FBX → Unity

## Cél és hatókör

Az első mérföldkő célja egyetlen, teljes testű Harcos karakter stabil alapjának elkészítése. Ez még nem a végleges játékbeli karakter és nem teljes MMORPG-rendszer. A modell legyen tiszta, megfelelően riggelt, Unity Humanoid-kompatibilis, animálható és mobilon futtatható.

A feladat sorrendje:
1. A jelenlegi Blender-fájl és modell állapotának felmérése.
2. Modell véglegesítése alapruhával, teljes testtel, helyes arányokkal és különálló, javítható mesh-részekkel.
3. Humanoid rig ellenőrzése; deformációs teszt vállnál, könyöknél, csípőnél, térdnél.
4. Alap animációk elkészítése és ellenőrzése.
5. FBX export, Unity import és Android build-próba.

## Kötelező alap animációk

- Idle – nyugodt állás, folyamatosan loopolható.
- Walk – előre járás, loopolható.
- Run – futás, loopolható.
- Attack_01 – egy egyszerű kardcsapás.
- Hit – rövid találati reakció.
- Death – földre kerülés, nem loopolható.

Az animációk első változatánál a mozgás legyen olvasható és stabil; a látványos effektek és összetett kombók későbbi mérföldkövek.

## Blender ellenőrzőlista

- A karakter teljes teste látható, nincs hiányzó végtag vagy rejtett, hibás mesh.
- Alkalmazott transzformációk; következetes méret és tengelyirány.
- Tiszta topológia az ízületek körül.
- A súlyozás nem okoz szétesést vagy extrém nyúlást.
- Az armatúra nevei és csontjai következetesek.
- A modell középpontja és talppontja megfelelő; a karakter a talajon áll.
- Textúrák és anyagok exportja ellenőrzött.

## Unity import és prefab

Javasolt mappák:
- `Assets/Divine2/Characters/Warrior/Model/`
- `Assets/Divine2/Characters/Warrior/Materials/`
- `Assets/Divine2/Characters/Warrior/Textures/`
- `Assets/Divine2/Characters/Warrior/Animations/`
- `Assets/Divine2/Characters/Warrior/Prefabs/`

Importbeállítások:
- Rig: **Humanoid**, Avatar Definition: Create From This Model.
- Animációknál csak az Idle/Walk/Run legyen loopolva.
- Anyagok és textúrák ne használjanak indokolatlanul nagy felbontást.
- A karakter legyen prefabként mentve, alapértelmezett mérettel és ellenőrzött talajérintkezéssel.

## Android teljesítmény – első célértékek

Ezek prototípus-célok, nem végleges garanciák:
- Egy karakter egyidejűleg a tesztjelenetben.
- Első körben egyetlen material slot, ha a modell minőségének romlása nélkül megoldható.
- Mobilra méretezett textúrák; kerülni kell a szükségtelen 4K textúrákat.
- Egyszerű, mobilbarát shader; ne legyen kötelező valós idejű, drága árnyék.
- ARM64 Android build és valódi készülékes ellenőrzés, ha elérhető.

## Elfogadási feltételek

A WARRIOR-01 akkor tekinthető késznek, ha:
1. A Blender-forrásfájl és az exportált FBX a repóban vagy dokumentált, elérhető helyen van.
2. A Unity Humanoid Avatar hiba nélkül létrejön.
3. Mind a hat animáció lejátszható; a loopolás helyes.
4. A karakter nem csúszik látványosan a talajon, és az ízületek nem deformálódnak súlyosan.
5. A karakter prefabként szerepel a Unity-projektben.
6. Elkészül egy Android ARM64 tesztbuild vagy – ha eszköz hiányzik – a build pontos hibája és a reprodukciós lépések dokumentálva vannak.
7. Minden módosítás külön branch/commit vagy PR, fájllistával és tesztelési leírással.

## Munkamegosztás

- **Ultron / helyi fejlesztés:** Blender-modell, rig, animációk, FBX-export, Unity-projektben végzett import- és buildteszt.
- **ChatGPT:** specifikáció, ellenőrzőlisták, Unity C# segédkódok és technikai review a GitHubra feltöltött fájlok alapján.
- **Projektgazda:** végső vizuális és játékmeneti döntések, elfogadás.

## Következő átadandó csomag

Kérjük, elsőként ne kezdj új kasztba vagy Map1-be. Küldd át:
- a jelenlegi Blender- és Unity-fájlok pontos listáját;
- képernyőképet a modellről elölről, oldalról és hátulról;
- a rig/animáció állapotát;
- az első FBX-et és a Unity import eredményét;
- a következő konkrét teendőket és esetleges blokkoló hibákat.

**Fontos:** ne jelölj késznek olyan elemet, amelyet nem lehet fájllal, képernyőképpel vagy reprodukálható teszttel igazolni.
