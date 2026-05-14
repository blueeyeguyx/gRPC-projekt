Ebben a projektben egy Kliens-Szerver alkalmazás van implementálva.
A program szerver része csatlakozik egy MySQL adatbázishoz, ami bérautók adatait tartalmazza egy táblában,
az autók bérléseinek időpontjait egy másik táblában, és egy user táblában a regisztrált felhasználókat.

Ahhoz hogy használjuk az alkalmazást, ezekre lesz szükségünk:
- .NET 8 SDK
- MySQL Server 8.0

Letöltés:
- .NET 8 SDK:
  https://dotnet.microsoft.com/en-us/download/dotnet/8.0
- MySQL Community Server:
  https://dev.mysql.com/downloads/mysql/

Miközben a MySQL-t telepítjük, jegyezzük meg, hogy milyen jelszót adtunk meg
a fiókunknak illetve milyen Porton működtetjük.
---------------------------------------------------------------------------------

Amint telepítettük a MySQL-t, futtassuk ezt a parancsot: mysql -u root -p
Gépeljük be a jelszót amit megadtunk korábban a telepítés során

Hozzunk létre egy adatbázist. Minimum 3 táblázata kell, hogy legyen, íme egy alap példa:

--Adatbazis letrehozasa
CREATE DATABASE carsharing;
USE carsharing;

--Tablak letrehozasa:
--felhasznalok
CREATE TABLE users (
    id INT AUTO_INCREMENT PRIMARY KEY,
    username VARCHAR(100) NOT NULL,
    password VARCHAR(100) NOT NULL,
    role VARCHAR(50) NOT NULL
);

--autok
CREATE TABLE cars (
    id INT PRIMARY KEY,
    licenseplate VARCHAR(50) NOT NULL,
    drive VARCHAR(50) NOT NULL,
    new BOOLEAN NOT NULL
);

--berlesek
CREATE TABLE rentals (
    id INT PRIMARY KEY,
    carid INT NOT NULL,
    rdate DATETIME NOT NULL,
    `from` DATETIME NOT NULL,
    `to` DATETIME NOT NULL,
    distance DOUBLE NOT NULL,
    FOREIGN KEY (carid) REFERENCES cars(id)
);

--feltoltes
INSERT INTO users (username, password, role)
VALUES 
('admin', 'admin', 'admin'),
('user', 'user', 'user');

INSERT INTO cars (id, licenseplate, drive, new)
VALUES
(1, 'ABC-123', 'diesel', true),
(2, 'XYZ-999', 'electric', false);

INSERT INTO rentals (id, carid, rdate, `from`, `to`, distance)
VALUES
(1, 1, '2026-05-01 10:00:00', '2026-05-01 10:00:00', '2026-05-01 12:00:00', 120.5),
(2, 2, '2026-05-02 09:00:00', '2026-05-02 09:00:00', '2026-05-02 11:30:00', 80.0);
-------------------------------------------------------------------------------------

Ha ezzel végeztünk, a projekt szerver mappájában hozzunk létre egy fájlt.
<Meghajto>\<Út a projekt gyökeréig>\"Kliens-szerver App"\Szerver <- ebbe a mappába kell létrehozni a fájlt.
A fájl neve legyen appsettings.json, a tartalma pedig csupán ennyi:

{
    "ConnectionStrings":{
        "Default" : "Server=localhost;Port=IDE_A_PORT;Database=carsharing;User Id=root;Password=IDE_A_JELSZAVAD"
    }
}

Ahol IDE_A_PORT-ot látsz, oda be kell illeszteni helyette azt a portot amit telepítéskor megadtál.
Ahol IDE_A_JELSZAVAD-ot látsz, oda be kell illeszteni helyette a jelszót amit használsz SQL-hez.
Példa:
{
    "ConnectionStrings":{
        "Default" : "Server=localhost;Port=3306;Database=carsharing;User Id=root;Password=jelszoJeLSzo223"
    }
}

Mentsük el a fájlt és ha megvagyunk, jöhet a következő lépés.
--------------------------------------------------------------------------------------
Ellenőrizzük, hogy megy-e az SQL:
netstat -ano | findstr :<port> (Windows) (Pl: netstat -ano | findstr :3306)
Test-NetConnection localhost -Port <port> (Windows, PowerShell) (Pl: Test-NetConnection localhost -Port 3306)

Ha megy akkor elindíthatjuk a programot. 

Használt technológiák:
-gRPC
-kliens-szerver architektúra
-MySQL
-proto
-Git
