using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace MLImageClassifier
{
    /// <summary>
    /// ML Görüntü Sınıflandırıcı uygulamasının ana formu.
    /// Görüntü işleme, özellik çıkarma ve k-NN sınıflandırmasını gösterir.
    /// </summary>
    public partial class Form1 : Form
    {
        private Bitmap originalImage;
        private Bitmap processedImage;
        private Bitmap edgeImage;
        private double[] currentFeatures;
        private KNearestNeighbors classifier;

        /// <summary>
        /// Formu başlatır ve ML sınıflandırıcıyı kurar.
        /// </summary>
        public Form1()
        {
            InitializeComponent();
            classifier = new KNearestNeighbors(k: 3); // k-NN için k=3 kullan
            currentFeatures = null;
            cmbProcessingType.SelectedIndex = 0; // Varsayılan olarak Gri Tonlama
        }

        /// <summary>
        /// "Görüntü Yükle" butonuna tıklama olayını işler.
        /// Bir görüntü seçmek için dosya iletişim kutusunu açar ve görüntüyü gösterir.
        /// </summary>
        private void btnLoadImage_Click(object sender, EventArgs e)
        {
            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    // Görüntüyü yükle
                    originalImage = new Bitmap(openFileDialog.FileName);
                    picOriginal.Image = originalImage;

                    // İşlenmiş görüntü ve özellikleri temizle
                    picProcessed.Image = null;
                    processedImage = null;
                    edgeImage = null;
                    currentFeatures = null;
                    dgvFeatures.Rows.Clear();
                    lblPredictionValue.Text = "Yok";

                    MessageBox.Show("Görüntü başarıyla yüklendi!", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Görüntü yüklenirken hata: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        /// <summary>
        /// "Görüntüyü İşle" butonuna tıklama olayını işler.
        /// Seçilen görüntü işleme işlemini uygular (gri tonlama, eşikleme veya kenar algılama).
        /// </summary>
        private void btnProcessImage_Click(object sender, EventArgs e)
        {
            if (originalImage == null)
            {
                MessageBox.Show("Lütfen önce bir görüntü yükleyin.", "Görüntü Yok", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                string processingType = cmbProcessingType.SelectedItem?.ToString() ?? "Gri Tonlama";

                switch (processingType)
                {
                    case "Gri Tonlama":
                        // Parlaklık formülü kullanarak gri tonlamaya dönüştür
                        processedImage = FeatureExtractor.ConvertToGrayscale(originalImage);
                        edgeImage = null; // Sadece gri tonlama için kenar görüntüsü yok
                        break;

                    case "Eşikleme":
                        // Önce gri tonlamaya dönüştür, sonra eşikleme uygula
                        Bitmap grayscale = FeatureExtractor.ConvertToGrayscale(originalImage);
                        processedImage = FeatureExtractor.ApplyThreshold(grayscale, threshold: 128);
                        grayscale.Dispose();
                        edgeImage = null;
                        break;

                    case "Kenar Algılama":
                        // Gri tonlamaya dönüştür, sonra kenar algılama uygula
                        Bitmap gray = FeatureExtractor.ConvertToGrayscale(originalImage);
                        edgeImage = FeatureExtractor.ApplyEdgeDetection(gray);
                        processedImage = edgeImage; // Kenar görüntüsünü göster
                        gray.Dispose();
                        break;
                }

                picProcessed.Image = processedImage;
                MessageBox.Show($"Görüntü {processingType} kullanılarak işlendi.", "İşleme Tamamlandı", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Görüntü işlenirken hata: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// "Özellik Çıkar" butonuna tıklama olayını işler.
        /// İşlenmiş görüntüden sayısal özellikler çıkarır ve gösterir.
        /// </summary>
        private void btnExtractFeatures_Click(object sender, EventArgs e)
        {
            if (processedImage == null)
            {
                MessageBox.Show("Lütfen önce bir görüntü işleyin.", "İşlenmiş Görüntü Yok", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                // İşlenmiş görüntüden özellikleri çıkar
                // Kenar algılama kullanıldıysa, kenar sayısı hesaplaması için kenar görüntüsünü geç
                currentFeatures = FeatureExtractor.ExtractFeatures(processedImage, edgeImage);

                // Özellikleri DataGridView'de göster
                dgvFeatures.Rows.Clear();
                string[] featureNames = FeatureExtractor.GetFeatureNames();

                for (int i = 0; i < currentFeatures.Length; i++)
                {
                    dgvFeatures.Rows.Add(
                        featureNames[i],
                        currentFeatures[i].ToString("F2")
                    );
                }

                MessageBox.Show("Özellikler başarıyla çıkarıldı!", "Özellik Çıkarma", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Özellik çıkarılırken hata: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// "Modeli Eğit" butonuna tıklama olayını işler.
        /// Mevcut görüntünün özelliklerini ve kullanıcının verdiği etiketi eğitim verilerine ekler.
        /// </summary>
        private void btnTrainModel_Click(object sender, EventArgs e)
        {
            if (currentFeatures == null)
            {
                MessageBox.Show("Lütfen önce özellik çıkarın.", "Özellik Yok", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string label = txtClassLabel.Text.Trim();
            if (string.IsNullOrEmpty(label))
            {
                MessageBox.Show("Lütfen bir sınıf etiketi girin (örn: 'Koyu', 'Aydınlık', 'Kenarlı').", "Etiket Yok", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                // Bir eğitim örneği oluştur ve sınıflandırıcıya ekle
                TrainingSample sample = new TrainingSample(currentFeatures, label);
                classifier.AddTrainingSample(sample);

                // Eğitim verileri görünümünü güncelle
                UpdateTrainingDataDisplay();

                MessageBox.Show($"'{label}' etiketi ile eğitim örneği eklendi.\nToplam eğitim örneği: {classifier.TrainingSampleCount}", 
                    "Eğitim Tamamlandı", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // Bir sonraki giriş için sınıf etiketi metin kutusunu temizle
                txtClassLabel.Clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Model eğitilirken hata: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// "Sınıf Tahmin Et" butonuna tıklama olayını işler.
        /// Çıkarılan özelliklere dayanarak mevcut görüntünün sınıfını tahmin etmek için k-NN kullanır.
        /// </summary>
        private void btnPredictClass_Click(object sender, EventArgs e)
        {
            if (currentFeatures == null)
            {
                MessageBox.Show("Lütfen önce özellik çıkarın.", "Özellik Yok", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (classifier.TrainingSampleCount == 0)
            {
                MessageBox.Show("Eğitim verisi yok. Lütfen en az bir örnekle modeli eğitin.", 
                    "Eğitim Verisi Yok", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                // k-NN kullanarak sınıfı tahmin et
                string predictedLabel = classifier.Predict(currentFeatures);
                lblPredictionValue.Text = predictedLabel;
                lblPredictionValue.ForeColor = Color.Blue;

                MessageBox.Show($"Tahmin edilen sınıf: {predictedLabel}", "Tahmin", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Sınıf tahmin edilirken hata: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Tüm eğitim örneklerini göstermek için eğitim verileri DataGridView'ini günceller.
        /// </summary>
        private void UpdateTrainingDataDisplay()
        {
            dgvTrainingData.Rows.Clear();
            var trainingSamples = classifier.GetTrainingSamples();

            foreach (var sample in trainingSamples)
            {
                // Özellikleri görüntüleme için string olarak biçimlendir
                string featuresString = string.Join(", ", sample.Features.Select(f => f.ToString("F1")));
                dgvTrainingData.Rows.Add(sample.Label, featuresString);
            }
        }

        /// <summary>
        /// Form kapatıldığında kaynakları temizler.
        /// </summary>
        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            // Görüntü kaynaklarını temizle
            originalImage?.Dispose();
            processedImage?.Dispose();
            edgeImage?.Dispose();
            base.OnFormClosed(e);
        }
    }
}

