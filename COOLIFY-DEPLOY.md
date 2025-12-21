# Coolify Deployment Guide - Hnoss Signature Matrix

## 🚀 Quick Deploy

### 1. In Coolify Dashboard

1. **New Resource** → **Docker Compose**
2. **Repository:** `https://github.com/EU-UNION-AI-PACT/Hnoss.Signature.Matrix.git`
3. **Branch:** `main`
4. **Docker Compose File:** `docker-compose.yml`

### 2. Environment Variables

Set these in Coolify's Environment section:

```env
# Required - SMTP Configuration
SMTP_HOST=smtp.ionos.de
SMTP_PORT=587
SMTP_USER=government.enterprise@trustedorbitscodex.eu
SMTP_PASSWORD=your-ionos-password
SMTP_FROM=SignatureMatrix <government.enterprise@trustedorbitscodex.eu>
ADMIN_EMAIL=government.enterprise@trustedorbitscodex.eu

# Optional - Feature Flags
VITE_ENABLE_EMAIL_NOTIFICATIONS=true
VITE_ENABLE_SMS_VERIFICATION=true

# Optional - Custom Port (default: 80)
PORT=80
```

### 3. Domain Configuration

In Coolify:
- **Domains** → Add your domain (e.g., `signature.yourdomain.com`)
- SSL will be auto-configured via Let's Encrypt

### 4. Deploy

Click **Deploy** → Coolify will:
1. Clone the repository
2. Build Docker images
3. Start containers
4. Configure reverse proxy
5. Setup SSL certificates

---

## 🏗️ Architecture

```
┌─────────────────┐
│   Coolify       │
│   Reverse Proxy │
│   (with SSL)    │
└────────┬────────┘
         │
    ┌────┴────┐
    │         │
┌───▼───┐ ┌──▼────┐
│Frontend│ │Backend│
│(Nginx) │ │(Node) │
│Port 80 │ │Port   │
│        │ │3005   │
└────────┘ └───────┘
```

### Services:

1. **Frontend** (Nginx)
   - Serves React SPA
   - Proxies API requests to backend
   - Port: 80 (internal)
   - Health check: `/health`

2. **Backend** (Node.js)
   - Express API server
   - Email notifications via IONOS
   - Port: 3005 (internal)
   - Health check: `/api/health`

---

## 🔧 Post-Deployment

### Check Logs

In Coolify:
- **Logs** → `frontend` or `backend`
- Look for startup messages:
  ```
  Backend: SignatureMatrix Backend Server Running on: http://localhost:3005
  Frontend: nginx started
  ```

### Test Endpoints

```bash
# Frontend health
curl https://your-domain.com/health

# Backend health (via proxy)
curl https://your-domain.com/api/health

# Test email notification
curl -X POST https://your-domain.com/api/notifications \
  -H "Content-Type: application/json" \
  -d '{
    "to": "admin@example.com",
    "subject": "Test",
    "type": "test",
    "data": {"message": "Testing deployment"}
  }'
```

---

## 🔒 Security

### Automatic:
- ✅ SSL/TLS via Let's Encrypt
- ✅ Security headers (nginx)
- ✅ Environment variables secured
- ✅ Network isolation (Docker bridge)

### Manual:
- Set strong SMTP password
- Use firewall rules in Coolify
- Enable Coolify's built-in security features

---

## 📊 Monitoring

### Health Checks
Both services have health checks:
- Frontend: Every 30s → `/health`
- Backend: Every 30s → `/api/health`

Coolify will auto-restart if unhealthy.

### Logs
Access via Coolify dashboard:
- Real-time streaming
- Historical logs
- Search functionality

---

## 🔄 Updates

### Auto-Deploy on Git Push:

1. In Coolify → **Settings** → **Git**
2. Enable **Auto Deploy**
3. Coolify watches `main` branch
4. Push updates → Auto rebuild & redeploy

### Manual Deploy:

1. Push changes to GitHub
2. In Coolify → Click **Redeploy**

---

## 🐛 Troubleshooting

### Frontend shows 502
```bash
# Check backend logs
docker logs signaturematrix-backend

# Verify backend is running
docker ps | grep signaturematrix
```

### Email not sending
```bash
# Check backend logs for SMTP errors
docker logs signaturematrix-backend | grep SMTP

# Verify environment variables
# In Coolify → Environment → Check SMTP_* values
```

### Build fails
```bash
# Check Coolify build logs
# Common issues:
# - Missing node_modules (npm ci will handle)
# - Port conflicts (check PORT env var)
# - Memory limits (increase in Coolify)
```

---

## 🎯 Performance

### Optimization Tips:

1. **Enable Gzip** (already configured in nginx)
2. **CDN** - Use Cloudflare in front of Coolify
3. **Caching** - Static assets cached for 1 year
4. **Health Checks** - Monitors service health

### Resource Requirements:

- **Frontend:** 256MB RAM, 0.5 CPU
- **Backend:** 512MB RAM, 1 CPU
- **Total:** ~768MB RAM minimum

---

## 📝 Environment Variables Reference

| Variable | Required | Default | Description |
|----------|----------|---------|-------------|
| `SMTP_HOST` | ✅ | - | IONOS SMTP server |
| `SMTP_PORT` | ✅ | 587 | SMTP port |
| `SMTP_USER` | ✅ | - | Your IONOS email |
| `SMTP_PASSWORD` | ✅ | - | IONOS password |
| `SMTP_FROM` | ✅ | - | Sender email |
| `ADMIN_EMAIL` | ✅ | - | Notification recipient |
| `PORT` | ❌ | 80 | Frontend external port |
| `VITE_ENABLE_EMAIL_NOTIFICATIONS` | ❌ | true | Enable emails |
| `VITE_ENABLE_SMS_VERIFICATION` | ❌ | true | Enable SMS |

---

## 🎉 Success!

After deployment, your app will be live at:
```
https://your-domain.com
```

Test the signature collection:
1. Navigate to `/signature-collection-canvas`
2. Fill out the form
3. Draw a signature
4. Submit → Email sent to ADMIN_EMAIL

---

**Support:** Check logs in Coolify dashboard  
**Updates:** Push to GitHub main branch  
**Rollback:** Use Coolify's deployment history
