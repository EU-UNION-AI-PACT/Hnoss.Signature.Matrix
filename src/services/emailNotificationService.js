/**
 * Email Notification Service
 * Sends automated notifications for new signature registrations
 * Target: government.enterprise@trustedorbitscodex.eu
 */

const ADMIN_EMAIL = 'government.enterprise@trustedorbitscodex.eu';
const API_ENDPOINT = import.meta.env.VITE_EMAIL_API_ENDPOINT || 'http://localhost:3005/api/notifications';

/**
 * Send registration notification email
 * @param {Object} registrationData - The registration data
 * @returns {Promise<Object>} - Response from email service
 */
export const sendRegistrationNotification = async (registrationData) => {
  try {
    const emailPayload = {
      to: ADMIN_EMAIL,
      subject: `Neue Signatur-Registrierung - ${registrationData.name}`,
      type: 'registration',
      data: {
        timestamp: new Date().toISOString(),
        registrant: {
          name: registrationData.name,
          email: registrationData.email,
          phone: registrationData.phone,
          age: registrationData.age,
          location: registrationData.location,
        },
        signature: {
          category: registrationData.selectedCategory,
          verificationStatus: {
            email: registrationData.emailVerified || false,
            sms: registrationData.smsVerified || false,
          },
          signatureId: registrationData.signatureId,
        },
        metadata: {
          ipAddress: registrationData.ipAddress,
          userAgent: registrationData.userAgent,
          sessionId: registrationData.sessionId,
        }
      }
    };

    // Send to backend API
    const response = await fetch(API_ENDPOINT, {
      method: 'POST',
      headers: {
        'Content-Type': 'application/json',
      },
      body: JSON.stringify(emailPayload),
    });

    if (!response.ok) {
      throw new Error(`Email notification failed: ${response.statusText}`);
    }

    const result = await response.json();
    console.log('✅ Registration notification sent successfully:', result);
    return result;

  } catch (error) {
    console.error('❌ Failed to send registration notification:', error);
    
    // Fallback: Log to console for monitoring
    console.log('📧 Registration Data (for manual notification):', {
      adminEmail: ADMIN_EMAIL,
      registrationData,
      timestamp: new Date().toISOString(),
    });

    // Don't throw - we don't want registration to fail if email fails
    return { success: false, error: error.message };
  }
};

/**
 * Send verification completion notification
 * @param {Object} verificationData - The verification completion data
 * @returns {Promise<Object>} - Response from email service
 */
export const sendVerificationCompleteNotification = async (verificationData) => {
  try {
    const emailPayload = {
      to: ADMIN_EMAIL,
      subject: `Verifizierung Abgeschlossen - ${verificationData.name}`,
      type: 'verification_complete',
      data: {
        timestamp: new Date().toISOString(),
        registrant: {
          name: verificationData.name,
          email: verificationData.email,
          phone: verificationData.phone,
        },
        verification: {
          emailVerifiedAt: verificationData.emailVerifiedAt,
          smsVerifiedAt: verificationData.smsVerifiedAt,
          signatureCompletedAt: verificationData.signatureCompletedAt,
          totalVerificationTime: verificationData.totalVerificationTime,
        },
        signature: {
          category: verificationData.category,
          signatureId: verificationData.signatureId,
          documentUrl: verificationData.documentUrl,
        }
      }
    };

    const response = await fetch(API_ENDPOINT, {
      method: 'POST',
      headers: {
        'Content-Type': 'application/json',
      },
      body: JSON.stringify(emailPayload),
    });

    if (!response.ok) {
      throw new Error(`Email notification failed: ${response.statusText}`);
    }

    const result = await response.json();
    console.log('✅ Verification notification sent successfully:', result);
    return result;

  } catch (error) {
    console.error('❌ Failed to send verification notification:', error);
    console.log('📧 Verification Data (for manual notification):', {
      adminEmail: ADMIN_EMAIL,
      verificationData,
      timestamp: new Date().toISOString(),
    });
    return { success: false, error: error.message };
  }
};

/**
 * Send daily summary report
 * @param {Object} summaryData - Daily statistics
 * @returns {Promise<Object>} - Response from email service
 */
export const sendDailySummaryReport = async (summaryData) => {
  try {
    const emailPayload = {
      to: ADMIN_EMAIL,
      subject: `Täglicher Bericht - ${new Date().toLocaleDateString('de-DE')}`,
      type: 'daily_summary',
      data: {
        date: new Date().toISOString(),
        statistics: {
          totalRegistrations: summaryData.totalRegistrations,
          verifiedSignatures: summaryData.verifiedSignatures,
          pendingVerifications: summaryData.pendingVerifications,
          failedVerifications: summaryData.failedVerifications,
        },
        categories: summaryData.categoryBreakdown,
        locations: summaryData.locationBreakdown,
        averageVerificationTime: summaryData.avgVerificationTime,
      }
    };

    const response = await fetch(API_ENDPOINT, {
      method: 'POST',
      headers: {
        'Content-Type': 'application/json',
      },
      body: JSON.stringify(emailPayload),
    });

    if (!response.ok) {
      throw new Error(`Email notification failed: ${response.statusText}`);
    }

    const result = await response.json();
    console.log('✅ Daily summary sent successfully:', result);
    return result;

  } catch (error) {
    console.error('❌ Failed to send daily summary:', error);
    return { success: false, error: error.message };
  }
};

/**
 * Test email notification service
 * @returns {Promise<Object>} - Test result
 */
export const testEmailNotification = async () => {
  try {
    const testPayload = {
      to: ADMIN_EMAIL,
      subject: 'Test: SignatureMatrix E-Mail-Benachrichtigung',
      type: 'test',
      data: {
        message: 'Dies ist eine Test-Benachrichtigung',
        timestamp: new Date().toISOString(),
        status: 'Service operational',
      }
    };

    const response = await fetch(API_ENDPOINT, {
      method: 'POST',
      headers: {
        'Content-Type': 'application/json',
      },
      body: JSON.stringify(testPayload),
    });

    if (!response.ok) {
      throw new Error(`Test email failed: ${response.statusText}`);
    }

    return await response.json();

  } catch (error) {
    console.error('❌ Email test failed:', error);
    return { success: false, error: error.message };
  }
};

export default {
  sendRegistrationNotification,
  sendVerificationCompleteNotification,
  sendDailySummaryReport,
  testEmailNotification,
  ADMIN_EMAIL,
};
