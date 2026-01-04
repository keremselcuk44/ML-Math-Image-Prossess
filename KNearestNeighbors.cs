using System;
using System.Collections.Generic;
using System.Linq;

namespace MLImageClassifier
{
    /// <summary>
    /// k-En Yakın Komşu (k-NN) sınıflandırma algoritmasını uygular.
    /// k en yakın eğitim örneğini bulmak için Öklid mesafesi kullanır ve
    /// çoğunluk oylaması kullanarak sınıf etiketini tahmin eder.
    /// </summary>
    public class KNearestNeighbors
    {
        private List<TrainingSample> trainingData;
        private int k; // Dikkate alınacak en yakın komşu sayısı

        /// <summary>
        /// Yeni bir k-NN sınıflandırıcı başlatır.
        /// </summary>
        /// <param name="k">Tahmin için kullanılacak en yakın komşu sayısı (varsayılan: 3)</param>
        public KNearestNeighbors(int k = 3)
        {
            this.k = k;
            this.trainingData = new List<TrainingSample>();
        }

        /// <summary>
        /// Sınıflandırıcıya bir eğitim örneği ekler.
        /// </summary>
        /// <param name="sample">Eklenecek eğitim örneği</param>
        public void AddTrainingSample(TrainingSample sample)
        {
            if (sample == null || sample.Features == null)
                throw new ArgumentException("Eğitim örneği ve özellikler null olamaz.");

            trainingData.Add(sample);
        }

        /// <summary>
        /// Tüm eğitim verilerini temizler.
        /// </summary>
        public void ClearTrainingData()
        {
            trainingData.Clear();
        }

        /// <summary>
        /// Eğitim örneklerinin sayısını alır.
        /// </summary>
        public int TrainingSampleCount => trainingData.Count;

        /// <summary>
        /// İki özellik vektörü arasındaki Öklid mesafesini hesaplar.
        /// Formül: sqrt(sum((a[i] - b[i])^2))
        /// </summary>
        /// <param name="features1">İlk özellik vektörü</param>
        /// <param name="features2">İkinci özellik vektörü</param>
        /// <returns>Öklid mesafesi</returns>
        private double CalculateDistance(double[] features1, double[] features2)
        {
            if (features1 == null || features2 == null)
                throw new ArgumentException("Özellik vektörleri null olamaz.");

            if (features1.Length != features2.Length)
                throw new ArgumentException("Özellik vektörleri aynı uzunlukta olmalıdır.");

            double sumSquaredDifferences = 0;
            for (int i = 0; i < features1.Length; i++)
            {
                double diff = features1[i] - features2[i];
                sumSquaredDifferences += diff * diff;
            }

            return Math.Sqrt(sumSquaredDifferences);
        }

        /// <summary>
        /// k-NN kullanarak verilen bir özellik vektörü için sınıf etiketini tahmin eder.
        /// Algoritma:
        /// 1. Tüm eğitim örneklerine olan mesafeyi hesapla
        /// 2. k en yakın komşuyu bul
        /// 3. Etiketlerinin çoğunluk oylamasını kullan
        /// </summary>
        /// <param name="features">Sınıflandırılacak özellik vektörü</param>
        /// <returns>Tahmin edilen sınıf etiketi</returns>
        public string Predict(double[] features)
        {
            if (trainingData.Count == 0)
                throw new InvalidOperationException("Eğitim verisi yok. Lütfen önce modeli eğitin.");

            if (features == null)
                throw new ArgumentException("Özellik vektörü null olamaz.");

            // Tüm eğitim örneklerine olan mesafeleri hesapla
            var distances = new List<(double distance, string label)>();
            foreach (var sample in trainingData)
            {
                double distance = CalculateDistance(features, sample.Features);
                distances.Add((distance, sample.Label));
            }

            // Mesafeye göre sırala ve k en yakın komşuyu al
            var nearestNeighbors = distances
                .OrderBy(d => d.distance)
                .Take(Math.Min(k, trainingData.Count))
                .ToList();

            // Çoğunluk oylaması: her etiketin oluşumlarını say
            var labelCounts = new Dictionary<string, int>();
            foreach (var neighbor in nearestNeighbors)
            {
                if (labelCounts.ContainsKey(neighbor.label))
                    labelCounts[neighbor.label]++;
                else
                    labelCounts[neighbor.label] = 1;
            }

            // En yüksek sayıya sahip etiketi döndür
            return labelCounts.OrderByDescending(x => x.Value).First().Key;
        }

        /// <summary>
        /// Tüm eğitim örneklerini alır (görüntüleme amaçlı).
        /// </summary>
        /// <returns>Tüm eğitim örneklerinin listesi</returns>
        public List<TrainingSample> GetTrainingSamples()
        {
            return new List<TrainingSample>(trainingData);
        }
    }
}

