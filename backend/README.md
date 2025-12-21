# SignatureMatrix Backend Setup

## Installation

```bash
cd backend
npm install
```

## Konfiguration

1. Kopiere `.env.example` zu `.env`:
   ```bash
   cp .env.example .env
   ```

2. Konfiguriere deine SMTP-Zugangsdaten in `backend/.env`:
   - Für **Gmail**: 
     - Aktiviere 2-Faktor-Authentifizierung
     - Erstelle ein App-Passwort: https://myaccount.google.com/apppasswords
     - Setze `SMTP_USER` und `SMTP_PASSWORD`

## Starten

```bash
# Im backend/ Verzeichnis
npm start

# Oder mit Auto-Reload
npm run dev
```

Server läuft dann auf: **http://localhost:3000**

## Testen

```bash
# Health check
curl http://localhost:3000/api/health

# Test email notification
curl -X POST http://localhost:3000/api/notifications \
  -H "Content-Type: application/json" \
  -d '{
    "to": "government.enterprise@trustedorbitscodex.eu",
    "subject": "Test",
    "body": "<h1>Test Email</h1>"
  }'
```

## Frontend starten

Kopiere auch die `.env.example` im Hauptverzeichnis:
```bash
cd ..
cp .env.example .env
npm start
```

Jetzt sind Frontend (Port 4028) und Backend (Port 3000) verbunden! 🚀
