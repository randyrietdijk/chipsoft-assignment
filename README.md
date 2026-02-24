# Document API casus
Deze API bevat de casus requirements voor het uitwisselen van documenten tussen een ziekenhuis en een verpleeghuis.
De functionaliteit omvat het aanmaken en ophalen van documenten, met logging en traceability van de uitwisseling.

## Architectuur & keuzes
- **Centrale service (`IDocumentService`)**: Verwerkt alle businesslogica, inclusief validatie en logging. Houdt de code overzichtelijk en herbruikbaar.
- **Repository pattern**: De service maakt gebruik van `IDocumentRepository` voor in-memory storage, waardoor de opslag eenvoudig vervangen kan worden door een echte database.
- **Controllers**: Minimalistisch; vertalen HTTP requests naar de service. Bevat geen businesslogica.
- **FluentValidation**: Mijn persoonlijke voorkeur voor validatie; krachtig en breed configureerbaar voor DTO's.
- **Geen command/query separation**: De casus is klein; alles blijft overzichtelijk binnen enkele classes (en 1 project).
- **Unit tests**: Er zijn tests aanwezig voor de service en validator.
- **Logging**: Gestructureerde logging van document-uitwisseling, zonder gevoelige content te loggen.
- **DTO mapping**: Het document (data)model wordt niet direct gebruikt.

## Endpoints
- `POST /api/v1/documents` > Document aanmaken
- `GET /api/v1/documents/{id}` > Document ophalen
- `GET /api/v1/documents?receiver={receiver}` > Haal alle documenten op voor een specifieke ontvanger

