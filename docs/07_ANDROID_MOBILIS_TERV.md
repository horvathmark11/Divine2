# Android mobilis kliens – technikai terv

Állapot: tervezési dokumentum. A beállítások és célértékek javaslatok; valódi Android-eszközön mérés nélkül nem tekinthetők igazoltnak.

## Cél

A Divine2 Unity-kliens Androidon is játszható legyen, első körben középkategóriás készüléken stabil teljesítménnyel. A látvány legyen skálázható, de a karakterek és a világ olvashatósága maradjon meg.

## Technológiai alap

- Unity LTS-verzió, URP render pipeline.
- Android ARM64 (IL2CPP) kiadás; minimum API-szintet a kiválasztott Unity-verzió és a ténylegesen használt csomagok alapján kell rögzíteni.
- Input System: érintéses vezérlés és később opcionális kontroller.
- A szerver legyen hiteles a fontos játékmeneti állapotokra: pozíció-ellenőrzés, sebzés, tárgydobás, pénz és karakterfejlődés ne kizárólag a kliens döntése legyen.

## Minőségi profilok

| Beállítás | Alacsony | Közepes | Magas |
|---|---:|---:|---:|
| Cél FPS | 30 | 30 | 60 |
| Árnyék | kikapcsolva / rövid | közepes | közepes |
| Textúra | 1K, ahol elég | 1K–2K | 2K |
| LOD | korai váltás | közepes | késői váltás |
| Utófeldolgozás | minimális | visszafogott | visszafogott |
| Látható effekt | korlátozott | közepes | magasabb limit |

Ezek induló profilok, nem mért teljesítményígéretek. A tényleges limitet Android-eszközteszt alapján kell beállítani.

## Kötelező optimalizálási szabályok

1. **URP:** mobilra szabott Renderer Asset; csak szükséges render feature-ök.
2. **Anyagok:** lehetőleg kevés shader-variáns és kevés anyagváltás; kerülni kell a felesleges áttetsző felületeket.
3. **Textúrák:** Androidon megfelelő tömörítés (ASTC, ha támogatott; kompatibilitási fallback), mipmap a 3D világ textúráin.
4. **LOD:** karakterekhez és nagyobb objektumokhoz legalább két részletességi szint, tesztelt váltási távolságokkal.
5. **Animáció:** culling és frissítési frekvencia távolság szerint; a játékos karakter animációja ne legyen ritkítva.
6. **Objektumok:** gyakran létrejövő lövedékek, találati effektek és sebzésszámok poolinggal működjenek.
7. **Fizika:** egyszerű colliderek; ne legyen minden díszítő elem dinamikus Rigidbody.
8. **UI:** mobil képernyőmérethez skálázott Canvas, safe area kezelése, olvasható érintési célpontok.
9. **Hő és memória:** hosszabb játékmenet alatt is mérni kell a memóriahasználatot és a hő miatti teljesítménycsökkenést.

## Android elfogadási kapu

A build csak akkor tekinthető teszteltnek, ha a következők rögzítve vannak:

- Unity-verzió, Android API-szint, ARM64/IL2CPP beállítás.
- APK/AAB build sikeres, telepíthető és elindul.
- Első belépés, karakter megjelenése, kamera, mozgás és UI érintéssel működik.
- Legalább 20 perces folyamatos próba; nincs összeomlás vagy játékot blokkoló hiba.
- FPS, memória és eszközhőmérséklet mérése a tesztkészülék megnevezésével.
- Alacsony/közepes/magas profil közötti váltás ellenőrizve.

## Következő technikai lépések

1. A tényleges Unity-projekt verziójának és render pipeline-jának rögzítése.
2. URP mobilprofil létrehozása.
3. Android build-beállítások és automatikus build-ellenőrzés.
4. Profilonkénti mérés valós készüléken.
5. A mérések alapján LOD-, textúra- és effektlimitek finomhangolása.

## Nem vállalt állítások

Ez a dokumentum nem jelenti azt, hogy létezik kész Android build, beállított URP projekt vagy elvégzett telefonos teszt. Ezek külön implementációs és mérési feladatok.