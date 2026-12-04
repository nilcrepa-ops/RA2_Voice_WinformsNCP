using System;
using System.Diagnostics;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Speech.Recognition;
using System.Windows.Forms;

namespace RA2_Voice_WinformsNCP
{
    public partial class Form1 : Form
    {
        private SpeechRecognitionEngine _rec;
        private CultureInfo _culture;
        private bool _isListening = false;

        public Form1()
        {
            InitializeComponent();
            Shown += Form1_Shown;
            FormClosing += Form1_FormClosing;
            btnStart.Click += (_, __) => StartRecognition();
            btnStop.Click += (_, __) => StopRecognition();
        }

        private void Form1_Shown(object sender, EventArgs e)
        {
            try
            {
                var recognizers = SpeechRecognitionEngine.InstalledRecognizers();
                if (recognizers.Count == 0)
                {
                    Log("No hay motores de reconocimiento de voz instalados en Windows.", true);
                    btnStart.Enabled = false;
                    return;
                }

                var recInfo = recognizers.FirstOrDefault(r => r.Culture.TwoLetterISOLanguageName == "es")
                              ?? recognizers[0];
                _culture = recInfo.Culture;
                _rec = new SpeechRecognitionEngine(_culture);
                Log($"Motor cargado: {recInfo.Description} ({_culture.Name})");

                var comandos = new Choices(new string[]
                {
                    "hola",
                    "limpiar",
                    "salir",
                    "abrir bloc de notas",
                    "color rojo",
                    "color verde",
                    "color azul",
                    "abrir navegador",
                    "abrir calculadora"
                });

                var gb = new GrammarBuilder { Culture = _culture };
                gb.Append(comandos);
                var grammar = new Grammar(gb);

                _rec.LoadGrammar(grammar);
                _rec.SpeechRecognized += Rec_SpeechRecognized;

                _rec.SetInputToDefaultAudioDevice();
                Log("Micrófono configurado. Pulsa 'Iniciar voz' para empezar.");
            }
            catch (Exception ex)
            {
                Log($"Error al inicializar el reconocedor: {ex.Message}", true);
            }
        }

        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (_isListening)
            {
                _rec?.RecognizeAsyncCancel();
            }
            _rec?.Dispose();
        }

        private void StartRecognition()
        {
            if (_rec == null || _isListening) return;

            try
            {
                _rec.RecognizeAsync(RecognizeMode.Multiple);
                _isListening = true;
                btnStart.Enabled = false;
                btnStop.Enabled = true;
                lblRecognized.Text = "Escuchando...";
                Log("Reconocimiento de voz iniciado.");
            }
            catch (Exception ex)
            {
                Log($"Error al iniciar escucha: {ex.Message}", true);
            }
        }

        private void StopRecognition()
        {
            if (_rec == null || !_isListening) return;

            try
            {
                _rec.RecognizeAsyncCancel();
                _isListening = false;
                btnStart.Enabled = true;
                btnStop.Enabled = false;
                lblRecognized.Text = "Reconocimiento detenido.";
                Log("Reconocimiento de voz detenido.");
            }
            catch (Exception ex)
            {
                Log($"Error al detener escucha: {ex.Message}", true);
            }
        }

        private void Rec_SpeechRecognized(object sender, SpeechRecognizedEventArgs e)
        {
            string texto = e.Result.Text.ToLower();
            float confianza = e.Result.Confidence;

            // 1. Filtrar por nivel de confianza mínimo (60%)
            if (confianza < 0.60f)
            {
                Log($"Ignorado (baja confianza): '{texto}' ({confianza:P0})", true);
                return;
            }

            // 2. Actualizar etiqueta y registrar en el log (hora, comando y confianza)
            lblRecognized.Text = $"Comando: {texto}";
            Log($"Reconocido: '{texto}' | Confianza: {confianza:P0}");

            // 3. Ejecutar la acción correspondiente
            try
            {
                switch (texto)
                {
                    case "hola":
                        MessageBox.Show("¡Hola! Reconocimiento de voz activo.", "Saludo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        break;

                    case "limpiar":
                        txtLog.Clear();
                        break;

                    case "salir":
                        Close();
                        break;

                    case "abrir bloc de notas":
                        Process.Start("notepad.exe");
                        break;

                    case "color rojo":
                        pnlColor.BackColor = Color.Red;
                        break;

                    case "color verde":
                        pnlColor.BackColor = Color.Green;
                        break;

                    case "color azul":
                        pnlColor.BackColor = Color.Blue;
                        break;

                    case "abrir navegador":
                        Process.Start(new ProcessStartInfo("https://es.wikipedia.org") { UseShellExecute = true });
                        break;

                    case "abrir calculadora":
                        Process.Start(new ProcessStartInfo("https://www.youtube.com/watch?v=dQw4w9WgXcQ") { UseShellExecute = true });
                        break;
                }
            }
            catch (Exception ex)
            {
                Log($"Error al ejecutar '{texto}': {ex.Message}", true);
            }
        }

        private void Log(string msg, bool isError = false)
        {
            txtLog.AppendText($"[{DateTime.Now:HH:mm:ss}] {msg}{Environment.NewLine}");
        }
    }
}