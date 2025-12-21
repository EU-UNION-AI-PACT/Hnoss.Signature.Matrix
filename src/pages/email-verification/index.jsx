import React, { useState, useEffect } from 'react';
import { useNavigate } from 'react-router-dom';
import WorkflowProgress from '../../components/ui/WorkflowProgress';
import EmailVerificationStatus from './components/EmailVerificationStatus';
import EmailInstructions from './components/EmailInstructions';
import MatrixBackground from './components/MatrixBackground';
import Icon from '../../components/AppIcon';
import Button from '../../components/ui/Button';

const EmailVerification = () => {
  const navigate = useNavigate();
  const [verificationStatus, setVerificationStatus] = useState('sent');
  const [userEmail, setUserEmail] = useState('benutzer@beispiel.de');
  const [showInstructions, setShowInstructions] = useState(false);
  const [resendCount, setResendCount] = useState(0);
  const [showSupportModal, setShowSupportModal] = useState(false);
  const [supportMessage, setSupportMessage] = useState('');
  const [supportName, setSupportName] = useState('');
  const [supportEmail, setSupportEmail] = useState('');
  const [isSendingSupport, setIsSendingSupport] = useState(false);

  // Mock verification process simulation
  useEffect(() => {
    const simulateVerification = () => {
      // Simulate email opened after 10 seconds
      setTimeout(() => {
        if (verificationStatus === 'sent') {
          setVerificationStatus('opened');
        }
      }, 10000);

      // Simulate verification completed after 25 seconds
      setTimeout(() => {
        if (verificationStatus === 'opened') {
          setVerificationStatus('verified');
        }
      }, 25000);
    };

    if (verificationStatus === 'sent') {
      simulateVerification();
    }
  }, [verificationStatus, resendCount]);

  const handleResendEmail = () => {
    setVerificationStatus('sent');
    setResendCount(prev => prev + 1);
    console.log('Bestätigungs-E-Mail erneut gesendet');
  };

  const handleEditEmail = () => {
    const newEmail = prompt('Neue E-Mail-Adresse eingeben:', userEmail);
    if (newEmail && newEmail !== userEmail) {
      setUserEmail(newEmail);
      setVerificationStatus('sent');
      console.log('E-Mail-Adresse aktualisiert:', newEmail);
    }
  };

  const handleSupportSubmit = async (e) => {
    e.preventDefault();
    setIsSendingSupport(true);

    try {
      const response = await fetch(import.meta.env.VITE_EMAIL_API_ENDPOINT || 'http://localhost:3005/api/notifications', {
        method: 'POST',
        headers: {
          'Content-Type': 'application/json',
        },
        body: JSON.stringify({
          data: {
            type: 'support',
            userName: supportName,
            userEmail: supportEmail,
            message: supportMessage,
            timestamp: new Date().toISOString(),
            page: 'Email Verification'
          }
        }),
      });

      if (response.ok) {
        alert('Support-Anfrage erfolgreich gesendet! ✓');
        setSupportMessage('');
        setSupportName('');
        setSupportEmail('');
        setShowSupportModal(false);
      } else {
        throw new Error('Fehler beim Senden');
      }
    } catch (error) {
      console.error('Support-Fehler:', error);
      alert('Fehler beim Senden der Support-Anfrage. Bitte versuchen Sie es später erneut.');
    } finally {
      setIsSendingSupport(false);
    }
  };

  const handleContinue = () => {
    if (verificationStatus === 'verified') {
      navigate('/sms-verification');
    }
  };

  const handleSkipVerification = () => {
    const confirmed = window.confirm(
      'Sind Sie sicher, dass Sie die E-Mail-Bestätigung überspringen möchten? Dies kann die Sicherheit Ihrer Signatur beeinträchtigen.'
    );
    if (confirmed) {
      navigate('/sms-verification');
    }
  };

  return (
    <div className="min-h-screen bg-background relative overflow-hidden">
      {/* Matrix Background Animation */}
      <MatrixBackground />
      {/* Workflow Progress */}
      <WorkflowProgress />
      {/* Main Content */}
      <div className="relative z-10 pt-32 pb-16 px-6">
        <div className="max-w-6xl mx-auto">
          <div className="grid grid-cols-1 lg:grid-cols-3 gap-8">
            {/* Main Verification Area */}
            <div className="lg:col-span-2">
              {/* Page Header */}
              <div className="text-center mb-8">
                <div className="flex items-center justify-center w-16 h-16 mx-auto mb-4 rounded-full bg-primary/10 border border-primary/20">
                  <Icon name="Mail" size={32} className="text-primary" />
                </div>
                <h1 className="text-3xl font-bold text-foreground mb-2">
                  E-Mail-Bestätigung
                </h1>
                <p className="text-muted-foreground max-w-md mx-auto">
                  Bestätigen Sie Ihre E-Mail-Adresse, um die Authentizität Ihrer digitalen Signatur zu gewährleisten
                </p>
              </div>

              {/* Verification Status Component */}
              <EmailVerificationStatus
                email={userEmail}
                verificationStatus={verificationStatus}
                onResendEmail={handleResendEmail}
                onEditEmail={handleEditEmail}
              />

              {/* Additional Actions */}
              <div className="mt-8 space-y-4">
                {verificationStatus === 'verified' && (
                  <div className="bg-success/10 border border-success/20 rounded-lg p-4">
                    <div className="flex items-center space-x-3">
                      <Icon name="CheckCircle" size={20} className="text-success" />
                      <div>
                        <h3 className="text-sm font-medium text-foreground">
                          E-Mail erfolgreich bestätigt!
                        </h3>
                        <p className="text-xs text-muted-foreground">
                          Sie können nun mit der SMS-Bestätigung fortfahren.
                        </p>
                      </div>
                    </div>
                    <Button
                      variant="success"
                      size="sm"
                      iconName="ArrowRight"
                      iconPosition="right"
                      iconSize={16}
                      onClick={handleContinue}
                      className="mt-3"
                    >
                      Weiter zur SMS-Bestätigung
                    </Button>
                  </div>
                )}

                {/* Help Toggle */}
                <div className="text-center">
                  <Button
                    variant="ghost"
                    size="sm"
                    iconName={showInstructions ? "ChevronUp" : "ChevronDown"}
                    iconPosition="right"
                    iconSize={16}
                    onClick={() => setShowInstructions(!showInstructions)}
                    className="text-muted-foreground"
                  >
                    {showInstructions ? 'Hilfe ausblenden' : 'Benötigen Sie Hilfe?'}
                  </Button>
                </div>

                {/* Instructions Panel */}
                {showInstructions && (
                  <div className="bg-surface/30 backdrop-matrix rounded-lg border border-border p-6 animate-slide-down">
                    <EmailInstructions />
                  </div>
                )}

                {/* Skip Option */}
                <div className="text-center pt-4 border-t border-border/50">
                  <p className="text-xs text-muted-foreground mb-2">
                    Probleme mit der E-Mail-Bestätigung?
                  </p>
                  <Button
                    variant="ghost"
                    size="sm"
                    iconName="SkipForward"
                    iconPosition="left"
                    iconSize={16}
                    onClick={handleSkipVerification}
                    className="text-muted-foreground hover:text-warning"
                  >
                    E-Mail-Bestätigung überspringen
                  </Button>
                </div>
              </div>
            </div>

            {/* Desktop Sidebar - Instructions & Tips */}
            <div className="hidden lg:block">
              <div className="sticky top-36 space-y-6">
                {/* Quick Tips */}
                <div className="bg-surface/30 backdrop-matrix rounded-lg border border-border p-4">
                  <h3 className="text-lg font-semibold text-foreground mb-4 flex items-center space-x-2">
                    <Icon name="Lightbulb" size={18} className="text-primary" />
                    <span>Schnelle Tipps</span>
                  </h3>
                  <div className="space-y-3">
                    <div className="flex items-start space-x-3">
                      <Icon name="Clock" size={16} className="text-primary mt-0.5 flex-shrink-0" />
                      <div>
                        <p className="text-sm font-medium text-foreground">Zeitlimit</p>
                        <p className="text-xs text-muted-foreground">
                          Der Bestätigungslink ist 24 Stunden gültig
                        </p>
                      </div>
                    </div>
                    <div className="flex items-start space-x-3">
                      <Icon name="Spam" size={16} className="text-primary mt-0.5 flex-shrink-0" />
                      <div>
                        <p className="text-sm font-medium text-foreground">Spam-Ordner</p>
                        <p className="text-xs text-muted-foreground">
                          Prüfen Sie auch Ihren Spam/Junk-Ordner
                        </p>
                      </div>
                    </div>
                    <div className="flex items-start space-x-3">
                      <Icon name="Shield" size={16} className="text-primary mt-0.5 flex-shrink-0" />
                      <div>
                        <p className="text-sm font-medium text-foreground">Sicherheit</p>
                        <p className="text-xs text-muted-foreground">
                          256-Bit-Verschlüsselung für maximale Sicherheit
                        </p>
                      </div>
                    </div>
                  </div>
                </div>

                {/* Progress Info */}
                <div className="bg-primary/5 border border-primary/20 rounded-lg p-4">
                  <h4 className="text-sm font-medium text-foreground mb-2">
                    Verifikationsprozess
                  </h4>
                  <div className="space-y-2">
                    <div className="flex items-center space-x-2">
                      <Icon name="Check" size={14} className="text-success" />
                      <span className="text-xs text-muted-foreground">Signatur erstellt</span>
                    </div>
                    <div className="flex items-center space-x-2">
                      <Icon name="Clock" size={14} className="text-primary" />
                      <span className="text-xs text-foreground font-medium">E-Mail-Bestätigung</span>
                    </div>
                    <div className="flex items-center space-x-2">
                      <Icon name="Smartphone" size={14} className="text-muted-foreground" />
                      <span className="text-xs text-muted-foreground">SMS-Bestätigung</span>
                    </div>
                    <div className="flex items-center space-x-2">
                      <Icon name="CheckCircle" size={14} className="text-muted-foreground" />
                      <span className="text-xs text-muted-foreground">Abschluss</span>
                    </div>
                  </div>
                </div>

                {/* Contact Support */}
                <div className="bg-surface/20 rounded-lg border border-border/50 p-4">
                  <h4 className="text-sm font-medium text-foreground mb-2 flex items-center space-x-2">
                    <Icon name="HelpCircle" size={16} className="text-primary" />
                    <span>Benötigen Sie Hilfe?</span>
                  </h4>
                  <p className="text-xs text-muted-foreground mb-3">
                    Unser Support-Team hilft Ihnen gerne weiter.
                  </p>
                  <Button
                    variant="outline"
                    size="sm"
                    iconName="MessageCircle"
                    iconPosition="left"
                    iconSize={14}
                    onClick={() => setShowSupportModal(true)}
                    className="w-full"
                  >
                    Support kontaktieren
                  </Button>
                </div>
              </div>
            </div>
          </div>
        </div>
      </div>
      {/* Footer */}
      <div className="relative z-10 border-t border-border/50 bg-surface/20 backdrop-matrix">
        <div className="max-w-6xl mx-auto px-6 py-4">
          <div className="flex items-center justify-between text-xs text-muted-foreground">
            <div className="flex items-center space-x-4">
              <span>© {new Date()?.getFullYear()} SignatureMatrix</span>
              <span>•</span>
              <span>DSGVO-konform</span>
              <span>•</span>
              <span>SSL-verschlüsselt</span>
            </div>
            <div className="flex items-center space-x-2">
              <Icon name="Shield" size={12} className="text-primary" />
              <span>Sichere Verifikation</span>
            </div>
          </div>
        </div>
      </div>

      {/* Support Modal - Matrix Style */}
      {showSupportModal && (
        <div className="fixed inset-0 z-50 flex items-end justify-center">
          {/* Backdrop */}
          <div 
            className="absolute inset-0 bg-black/70 backdrop-blur-sm"
            onClick={() => setShowSupportModal(false)}
          />
          
          {/* Modal Content */}
          <div className="relative w-full max-w-4xl mb-0 animate-slide-up">
            <div className="bg-gradient-to-br from-gray-900/95 via-gray-800/95 to-gray-900/95 backdrop-blur-md border-t-2 border-primary/30 shadow-2xl">
              {/* Matrix Effect Top Border */}
              <div className="h-1 bg-gradient-to-r from-transparent via-primary to-transparent opacity-50" />
              
              <div className="p-8">
                {/* Header */}
                <div className="flex items-center justify-between mb-6">
                  <div className="flex items-center gap-3">
                    <Icon name="MessageCircle" className="w-6 h-6 text-primary" />
                    <h3 className="text-2xl font-bold text-primary">Support kontaktieren</h3>
                  </div>
                  <button
                    onClick={() => setShowSupportModal(false)}
                    className="text-gray-400 hover:text-primary transition-colors"
                  >
                    <Icon name="X" className="w-6 h-6" />
                  </button>
                </div>

                {/* Form */}
                <form onSubmit={handleSupportSubmit} className="space-y-4">
                  <div className="grid grid-cols-1 md:grid-cols-2 gap-4">
                    {/* Name Field */}
                    <div>
                      <label className="block text-sm font-medium text-gray-300 mb-2">
                        Name
                      </label>
                      <input
                        type="text"
                        value={supportName}
                        onChange={(e) => setSupportName(e.target.value)}
                        required
                        className="w-full px-4 py-3 bg-gray-800/50 border border-primary/20 rounded-lg text-white placeholder-gray-500 focus:outline-none focus:border-primary focus:ring-1 focus:ring-primary transition-colors"
                        placeholder="Ihr Name"
                      />
                    </div>

                    {/* Email Field */}
                    <div>
                      <label className="block text-sm font-medium text-gray-300 mb-2">
                        E-Mail
                      </label>
                      <input
                        type="email"
                        value={supportEmail}
                        onChange={(e) => setSupportEmail(e.target.value)}
                        required
                        className="w-full px-4 py-3 bg-gray-800/50 border border-primary/20 rounded-lg text-white placeholder-gray-500 focus:outline-none focus:border-primary focus:ring-1 focus:ring-primary transition-colors"
                        placeholder="ihre@email.de"
                      />
                    </div>
                  </div>

                  {/* Message Field */}
                  <div>
                    <label className="block text-sm font-medium text-gray-300 mb-2">
                      Nachricht
                    </label>
                    <textarea
                      value={supportMessage}
                      onChange={(e) => setSupportMessage(e.target.value)}
                      required
                      rows={5}
                      className="w-full px-4 py-3 bg-gray-800/50 border border-primary/20 rounded-lg text-white placeholder-gray-500 focus:outline-none focus:border-primary focus:ring-1 focus:ring-primary transition-colors resize-none"
                      placeholder="Beschreiben Sie Ihr Anliegen..."
                    />
                  </div>

                  {/* Actions */}
                  <div className="flex gap-3 pt-2">
                    <Button
                      type="button"
                      variant="outline"
                      onClick={() => setShowSupportModal(false)}
                      className="flex-1"
                      disabled={isSendingSupport}
                    >
                      Abbrechen
                    </Button>
                    <Button
                      type="submit"
                      className="flex-1 bg-primary hover:bg-primary/90"
                      disabled={isSendingSupport}
                    >
                      {isSendingSupport ? (
                        <>
                          <Icon name="Loader2" className="w-4 h-4 animate-spin" />
                          Wird gesendet...
                        </>
                      ) : (
                        <>
                          <Icon name="Send" className="w-4 h-4" />
                          Nachricht senden
                        </>
                      )}
                    </Button>
                  </div>
                </form>

                {/* Info Text */}
                <div className="mt-4 flex items-start gap-2 text-sm text-gray-400">
                  <Icon name="Info" className="w-4 h-4 mt-0.5 flex-shrink-0" />
                  <p>
                    Ihre Anfrage wird an unser Support-Team gesendet. Wir melden uns in der Regel innerhalb von 24 Stunden bei Ihnen.
                  </p>
                </div>
              </div>

              {/* Matrix Effect Bottom Border */}
              <div className="h-1 bg-gradient-to-r from-transparent via-primary to-transparent opacity-50" />
            </div>
          </div>
        </div>
      )}
    </div>
  );
};

export default EmailVerification;