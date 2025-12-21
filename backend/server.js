#!/usr/bin/env node
/**
 * SignatureMatrix Backend Server
 * Simple Express server for email notifications
 */

const express = require('express');
const cors = require('cors');
const nodemailer = require('nodemailer');
require('dotenv').config();

const app = express();
const PORT = process.env.PORT || 3000;

// Middleware
app.use(cors());
app.use(express.json());

// Email configuration
const transporter = nodemailer.createTransport({
  host: process.env.SMTP_HOST || 'smtp.gmail.com',
  port: process.env.SMTP_PORT || 587,
  secure: false,
  auth: {
    user: process.env.SMTP_USER,
    pass: process.env.SMTP_PASSWORD,
  },
});

// Health check endpoint
app.get('/api/health', (req, res) => {
  res.json({ status: 'ok', timestamp: new Date().toISOString() });
});

// Email notification endpoint
app.post('/api/notifications', async (req, res) => {
  try {
    const { to, subject, body, data, type } = req.body;

    console.log('📧 Sending email notification:', {
      to,
      subject,
      type: type || 'notification',
      timestamp: new Date().toISOString(),
    });

    // Generate HTML body from data if body not provided
    let htmlBody = body;
    if (!htmlBody && data) {
      htmlBody = `
        <h2>${subject}</h2>
        <div style="font-family: Arial, sans-serif; padding: 20px; background: #f5f5f5;">
          <div style="background: white; padding: 20px; border-radius: 8px;">
            <pre style="background: #f8f8f8; padding: 15px; border-radius: 4px; overflow: auto;">
${JSON.stringify(data, null, 2)}
            </pre>
          </div>
        </div>
      `;
    }

    // Send email
    const info = await transporter.sendMail({
      from: process.env.SMTP_FROM || '"SignatureMatrix" <noreply@signaturematrix.com>',
      to,
      subject,
      html: htmlBody,
      text: htmlBody ? htmlBody.replace(/<[^>]*>/g, '') : JSON.stringify(data, null, 2),
    });

    console.log('✓ Email sent successfully:', info.messageId);

    res.json({
      success: true,
      messageId: info.messageId,
      timestamp: new Date().toISOString(),
    });
  } catch (error) {
    console.error('✗ Email sending failed:', error);
    res.status(500).json({
      success: false,
      error: error.message,
      timestamp: new Date().toISOString(),
    });
  }
});

// Start server
app.listen(PORT, () => {
  console.log(`
╔════════════════════════════════════════════════════════╗
║   SignatureMatrix Backend Server                      ║
║   Running on: http://localhost:${PORT}                    ║
║   Email notifications: ENABLED                        ║
║   Target: government.enterprise@trustedorbitscodex.eu ║
╚════════════════════════════════════════════════════════╝
  `);
});

// Graceful shutdown
process.on('SIGTERM', () => {
  console.log('🛑 SIGTERM received. Shutting down gracefully...');
  process.exit(0);
});

process.on('SIGINT', () => {
  console.log('\n🛑 SIGINT received. Shutting down gracefully...');
  process.exit(0);
});
