# 🚀 SignatureMatrix - Quick Start

## ✅ Server Status

**Beide Server laufen erfolgreich!**

| Service | Port | URL |
|---------|------|-----|
| **Frontend** | 4028 | http://localhost:4028/ |
| **Backend** | 3005 | http://localhost:3005 |

---

## 🌐 App Öffnen

### Methode 1: Manuelle URL
1. Öffne deinen Browser (Firefox, Chrome, Edge, etc.)
2. Gebe ein: **`http://localhost:4028/`**
3. Enter drücken

### Methode 2: Terminal
```bash
xdg-open http://localhost:4028/
```

### Methode 3: Simple Browser (VS Code)
- Bereits funktionierend! ✅

---

## 🔧 Cache-Probleme beheben

Falls du einen **weißen Bildschirm** siehst:

### In jedem Browser:
- **Hard Reload:** `Ctrl + Shift + R` (Linux)
- **Oder:** `Ctrl + F5`

### Cache komplett löschen:
**Firefox:**
```
Menü → Einstellungen → Datenschutz & Sicherheit → 
Cookies und Website-Daten → Daten entfernen
```

**Chrome/Chromium:**
```
Menü → Weitere Tools → Browserdaten löschen → 
Cache auswählen → Daten löschen
```

---

## 🧪 Email-System testen

1. **Öffne:** http://localhost:4028/
2. **Navigiere zu:** "Signature Collection Canvas"
3. **Fülle das Formular aus:**
   - Name, Email, Telefon, Alter, Ort
4. **Erstelle eine Signatur** auf dem Canvas
5. **Klicke:** "Weiter zur Verifizierung"

**→ Email wird automatisch an `government.enterprise@trustedorbitscodex.eu` gesendet!**

---

## 📧 Backend Email-Test (manuell)

```bash
curl -X POST http://localhost:3005/api/notifications \
  -H "Content-Type: application/json" \
  -d '{
    "to": "government.enterprise@trustedorbitscodex.eu",
    "subject": "Test Email",
    "type": "test",
    "data": {
      "message": "Dies ist ein Test",
      "timestamp": "'$(date)'"
    }
  }'
```

---

## 🔄 Server neu starten

### Alle Prozesse beenden:
```bash
pkill -9 -f "node.*server|vite"
```

### Backend starten:
```bash
cd /run/media/sacredwizardsholystars/5B7DC67B2C2F8119/signaturematrix-main/backend
npm start &
```

### Frontend starten:
```bash
cd /run/media/sacredwizardsholystars/5B7DC67B2C2F8119/signaturematrix-main
npm start &
```

---

## ⚠️ Troubleshooting

### "Connection refused" Fehler
**Lösung:** Server laufen nicht
```bash
# Prüfen:
lsof -i :4028 -i :3005

# Wenn leer → Server starten (siehe oben)
```

### "White Screen" Problem
**Ursache:** Browser-Cache  
**Lösung:** Hard Reload (`Ctrl + Shift + R`) oder Cache löschen

### Email kommt nicht an
**Checklist:**
- ✅ Backend läuft? `lsof -i :3005`
- ✅ `.env` Datei im backend/ Ordner vorhanden?
- ✅ IONOS Zugangsdaten korrekt?
- ✅ Internet-Verbindung aktiv?

---

## 📁 Wichtige Dateien

| Datei | Zweck |
|-------|-------|
| `.env` | Frontend-Konfiguration (VITE_*) |
| `backend/.env` | Backend & SMTP-Konfiguration |
| `DEBUG.md` | Vollständige Fehleranalyse |
| `.eslintrc.json` | Code-Qualität Prüfung |

---

## 🎯 Nächste Schritte

1. ✅ **Server laufen** (bereits erledigt!)
2. 🌐 **App öffnen:** http://localhost:4028/
3. 🎨 **Design testen:** Navigation durchklicken
4. 📧 **Email testen:** Formular ausfüllen & absenden
5. 📊 **Backend Log prüfen:** Terminal für Email-Bestätigung checken

---

**Viel Erfolg! 🚀**

*Erstellt: 21. Dezember 2025*  
*Breakpoint: 21:16 - Working Version*
