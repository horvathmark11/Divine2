# Divine2 – Mobfejlődés 1–100. szint

Állapot: első balansz- és tartalmi vázlat. A pontos statok, dropok és spawn-sűrűség csak játékteszt után véglegesíthetők. A **Divine Sárkány külön főboss**, nem része a normál moblistának.

## Fejlődési sávok

| Játékosszint | Mobcsalád / példák | Harci tanulási cél |
|---|---|---|
| 1–5 | Vad kutya, farkaskölyök, gyenge farkas | Alap célzás, mozgás, első ütések |
| 6–10 | Éhes farkas, vaddisznó | Több HP, lassabb erős támadás |
| 11–15 | Szürke farkas, medvekölyök | Csoportos mobok és pozicionálás |
| 16–20 | Vad medve, fekete medve | Erősebb közelharci ellenfél |
| 21–25 | Vad íjász, útonálló | Távolsági támadás és megszakítás |
| 26–30 | Haramiavezér, haramia őr | Vegyes csoportok, prioritásos célpont |
| 31–35 | Vad ork, ork harcos | Páncélosabb ellenfél |
| 36–40 | Ork íjász, ork kapitány | Közel- és távolsági kombináció |
| 41–45 | Sivatagi sakál, skorpió | Mérgezés vagy rövid debuff |
| 46–50 | Sivatagi rabló, skorpióvezér | Területkontroll és ellenállás |
| 51–55 | Jégfarkas, jégmedve | Lassító hatás, elemi ellenállás |
| 56–60 | Jégkatona, fagyőr | Erősebb védelem, telegráfált skill |
| 61–65 | Démoni katona, démoni íjász | Veszélyes célpontkombináció |
| 66–70 | Démoni őr, démoni parancsnok | Mini-elit és csapatmunka |
| 71–75 | Sötét templomőr, árnyharcos | Gyors mozgás, rövid kontroll |
| 76–80 | Árnyvarázsló, árnykapitány | Varázslat-megszakítás és fókusz |
| 81–85 | Sárkányvölgyi harcos, sárkányőr | Magasabb sebzés, jól olvasható támadás |
| 86–90 | Sárkányfióka, lángőr | Tűzsebzés és területi támadás |
| 91–95 | Ősi sárkányőr, lángparancsnok | Elit csoportok, mechanikák |
| 96–100 | Ősi őrző, Divine elit őr | Végjátékra felkészítő kihívás |

## Mob-típusok
- Normál: egyértelmű alap támadás és kiszámítható aggro.
- Távolsági: lövedék/varázslat, jól látható előkészítéssel.
- Elit: több HP, egyedi képesség, külön jutalom.
- Mini-boss: külön mechanika és hosszabb újraéledés.
- Főboss: külön encounter, saját belépési és jutalmazási rendszer.

## Divine Sárkány – külön főboss
- Nagyméretű, tűzokádó sárkány, a játék egyik legnehezebb kihívása.
- Saját aréna, belépési NPC, előre jelzett támadási minták és csapatmechanikák.
- Nem jelenik meg a normál 1–100 mobtáblázatban.
- A pontos szint, HP, sebzés, belépési feltétel és jutalom későbbi közös balanszfeladat.

## Drop- és spawn-szabályok
- Minden mobnál külön adat: mob_id, szint, család, típus, HP, sebzés, védelem, mozgás, aggro, respawn, XP, drop-tábla.
- A drop és XP szerveroldalon számolódjon; a kliens ne dönthesse el a jutalmat.
- A mobzónák fokozatosan vezessék a játékost a következő szinttartományba.
- Ne legyen olyan spawn, ahol a játékos belépéskor egyszerre túl sok mob aggróját kapja.
- A drop-táblákat és statokat mérések után kell beállítani, nem találomra véglegesíteni.

## Elfogadási feltételek
- Minden szinttartományban van megfelelő ellenfél és világos nehézségi emelkedés.
- A mobok sziluettje és támadása felismerhető.
- A Divine Sárkány külön főboss.
- XP, drop és respawn szerveroldali és naplózott.
