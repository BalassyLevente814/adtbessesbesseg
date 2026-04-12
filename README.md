 # 📊 Adatbázis feladat
 Fejlesztői dokumentáció 
 1.  Adatbázis-struktúra és Relációk

 Az alkalmazás egy relációs adatbázis-modellre épül, amely három fő entitást és azok kapcsolatait kezeli. A struktúra célja a redundancia minimalizálása és    az adatintegritás megőrzése. 
 - felhasznalo tábla: Ez az alapvető törzsadattábla. Tartalmazza a regisztrált tagok személyes adatait és az utolsó aktivitásuk időpontját. Az id mező az elsődleges kulcs (Primary Key).
 - hirfolyam tábla: A fórum tematikus egységeit tárolja. Itt található egy idegen kulcs (moderator), amely a felhasznalo.id-ra mutat, megvalósítva ezzel a moderátori szerepkört.
 - uzenet tábla: Ez a központi tranzakciós tábla. Kapcsolati táblaként is funkcionál, hiszen minden rekordja tartalmazza a küldő felhasználó (f_id) és a cél-hírfolyam (h_id) azonosítóját. Ez egy 1:N (egy a többhöz) kapcsolat: egy felhasználó több üzenetet írhat, és egy hírfolyamhoz több üzenet tartozhat.

 2.  Alkalmazott SQL technológiák és algoritmusok 

A feladatmegoldás során a modern SQL-99 szabványokat követtük: 
- Összekapcsolási stratégiák: Elsősorban az INNER JOIN záradékot használtuk. Ez biztosítja, hogy csak olyan rekordok jelenjenek meg, amelyek mindkét táblában rendelkeznek kapcsolódó adattal (pl. csak olyan moderátorokat listázunk, akik létező hírfolyamhoz vannak rendelve).
- Szövegbányászat: A LIKE operátort alkalmaztuk % joker karakterekkel a tartalom alapú kereséshez. A 6cimtartalom feladatnál a CONCAT() függvénnyel dinamikusan képeztük a keresési mintát, ami rugalmasabb megoldást nyújt a statikus szövegbeírásnál.
- Aggregáció és csoportosítás: A statisztikai adatokhoz (pl. üzenetek száma hírfolyamonként) a COUNT() aggregáló függvényt használtuk a GROUP BY utasítással párosítva.
- Allekérdezések (Subqueries): A komplexebb logikai feltételeknél (pl. a legelső üzenet írójának megkeresése vagy az inaktív felhasználók szűrése) allekérdezéseket alkalmaztunk, hogy elkerüljük a többszöri, manuális adatlekérést.

Felhasználó dokumentáció
1. Bevezetés

A projekt célja a fórum adatbázisában tároló adatok strukturált elemzése. A megoldás 9 különböző üzleti/adminisztrátori kérdésre ad választ automatizált lekérdezések formájában. 

2. A rendszer használatba vétele

A lekérdezések futtatásához az alábbi lépések szükségesek: 
- Nyissa meg az adatbázis-kezelő szoftvert (pl. MySQL Workbench, HeidiSQL vagy phpMyAdmin).
- Hozza létre az adatbázist a mellékelt forum.sql állomány importálásával.
- Töltse be a 3csakegy.sql fájlt a parancssori ablakba vagy a Query editorba.
- A parancsok futtatása után az eredmények az alsó adatrács (Data Grid) felületen fognak megjelenni.


  2felelos (Moderátorlista): Megmutatja, melyik hírfolyamért melyik felhasználó a felelős az elérhetőségeivel együtt. 

  3hajtas (Kulcsszavas kereső): Kilistázza az összes olyan hozzászólást, ami kerékpározással kapcsolatos témát érint. 

  4nevrokon (Névazonosság szűrés): Adminisztratív eszköz a hasonló nevű, de különböző azonosítójú felhasználók kiszűrésére. 

  5forgalom (Népszerűségi statisztika): Segít meghatározni, mely hírfolyamok generálják a legnagyobb forgalmat. 

  6cimtartalom (Önhivatkozó üzenetek): Azokat a posztokat gyűjti össze, ahol a felhasználó megemlíti a hírfolyam nevét. 

  7napiszam (Aktivitásmérő): Egy adott napra vonatkozó egyedi látogatószámot (hozzászólók száma) ad vissza. 

  8inaktivak (Tisztítási segédlet): Azon tagok listája, akik évek óta nem léptek be és üzenetet sem küldtek a vizsgált napon. 

  9elektromos (Célzott időszaki riport): Specifikus szűrés az "e-bike" témára, egy meghatározott délutáni idősávban. 

  10kezdo ("Nap indítója" elemzés): Megkeresi a nap legelső hozzászólóját, és megadja az ő aznapi utolsó aktivitását. 

 





# 🚗 Sebesség – Digitális kultúra érettségi feladat (E2513)

WPF alkalmazás C# nyelven, amely egy közúti útszakasz sebességhatárait elemzi egy szöveges adatfájl alapján.

---

## 📋 A program célja

A program beolvassa az `ut.txt` adatfájlt, és az alábbi kérdésekre ad választ:

- Milyen **települések** találhatók az úton?
- Mi volt a **legkisebb sebességhatár** az első X km-en?
- Az út **hány százaléka** vezet belterületen?
- Egy adott városban **hány sebességkorlátozó tábla** van, és **milyen hosszú** az út?
- Melyik a beírt városhoz **legközelebb eső** szomszéd település?

---

## 🖥️ Rendszerkövetelmények

- Windows 10 vagy újabb
- [.NET 8](https://dotnet.microsoft.com/download) futtatókörnyezet
- Visual Studio 2022 (fejlesztéshez)

---

## 🚀 Használat

### 1. Fájl betöltése
A program megnyitása után a **főablakban** két gomb fogad:
- `2. feladat` – kettes feladat megnyitása
- `3. feladat` – hármas feladat megnyitása

A **3. feladat** gombra kattintva megnyílik a Sebesség ablak.

A `📂 Tallózás` gombbal válaszd ki az `ut.txt` fájlt, majd kattints a `▶ Beolvasás` gombra.

### 2. Feladatok

| Gomb | Mit csinál | Szükséges bemenet |
|------|-----------|-------------------|
| 2. feladat – Települések listája | Kiírja az összes település nevét | – |
| 3. feladat – Min. sebesség | Megadja a legkisebb sebességhatárt | Szakasz hossza km-ben |
| 4. feladat – Belterületi arány | Megadja az út belterületi arányát | – |
| 5. feladat – Város adatai | Táblák száma és úthossz egy városban | Városnév |
| 6. feladat – Legközelebbi | Megadja a legközelebbi szomszéd várost | Városnév |

---

## 📁 Az adatfájl formátuma (`ut.txt`)

Az első sor az út teljes hossza méterben. A további sorok egy távolságot és egy értéket tartalmaznak:

```
105601          ← az út teljes hossza (méter)
999 70          ← sebességkorlátozó tábla (70 km/h)
1242 #          ← kereszteződés (visszaáll az alapra)
2520 Varos301   ← település kezdete
3300 %          ← sebességkorlátozás feloldása
5830 ]          ← település vége
```

| Érték | Jelentés |
|-------|---------|
| Szám (10–90) | Sebességkorlátozó tábla |
| Szöveg (4–30 kar.) | Település kezdete |
| `]` | Település vége |
| `#` | Kereszteződés vagy bekötőút |
| `%` | Sebességkorlátozás feloldása |

---

## ⚙️ Sebességszabályok

| Helyzet | Érvényes sebesség |
|---------|------------------|
| Alapértelmezett (kint) | 90 km/h |
| Alapértelmezett (belterület) | 50 km/h |
| Aktív sebességtábla | A tábla értéke |
| Kereszteződés (`#`) vagy feloldás (`%`) | Visszaáll az alapra |
| Városból kilépés (`]`) | Visszaáll 90 km/h-ra, tábla törlődik |

---

## 🗂️ Projektstruktúra

```
adtbessesbesseg/
├── MainWindow.xaml         # Főablak (feladatválasztó)
├── MainWindow.xaml.cs
├── harmasfeladat.xaml      # 3. feladat ablaka
├── harmasfeladat.xaml.cs   # 3. feladat logikája
├── kettesfeladat.xaml      # 2. feladat ablaka
└── kettesfeladat.xaml.cs
```

---

## 👤 Szerzők

Készítette: **[Handl Berta, Balássy Levente]**
Tantárgy: Digitális kultúra – emelt szintű érettségi gyakorlati vizsga
Feladat: E2513 – 3. feladat (Sebesség)
