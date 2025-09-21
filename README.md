 programet tjekker, om en bruger kan få adgang til systemet, afhængigt af brugernavnet, adgangskoden og bruger-ID'et.
Valideringen:
Brugernavn/userbname Skal være mindst 3 tegn langt.
Kode:
Skal indeholde mindst en af disse: `$`, `|`, `@`.
 Skal være mindst 20 tegn lang for administratorer og 16 tegn lang for almindelige brugere.
 Bruger ID
 Brugeren bliver betragtet som administrator, hvis bruger-ID'et er større end 65536.

Man bliver bedt om at indtaste disse info 
1. Brugernavn
2. Adgangskode
3. Bruger-ID

Her tjekkes der brugernavn og kode er gyldig så der succes. Hvis ikke er det fordi der er en fejl og der får man meddelsen
