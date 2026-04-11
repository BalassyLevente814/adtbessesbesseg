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
