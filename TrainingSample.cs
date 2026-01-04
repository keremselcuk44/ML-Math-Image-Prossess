namespace MLImageClassifier
{
    /// <summary>
    /// Özellik vektörü ve sınıf etiketi ile bir eğitim örneğini temsil eder.
    /// k-NN sınıflandırması için kullanılır.
    /// </summary>
    public class TrainingSample
    {
        /// <summary>
        /// Bir görüntüden çıkarılan özellik vektörü.
        /// Her eleman bir sayısal özelliği temsil eder (örn: ortalama parlaklık, kenar sayısı, vb.).
        /// </summary>
        public double[] Features { get; set; }

        /// <summary>
        /// Bu eğitim örneği için sınıf etiketi (örn: "Koyu", "Aydınlık", "Kenarlı").
        /// </summary>
        public string Label { get; set; }

        /// <summary>
        /// Yeni bir eğitim örneği başlatır.
        /// </summary>
        /// <param name="features">Özellik vektörü</param>
        /// <param name="label">Sınıf etiketi</param>
        public TrainingSample(double[] features, string label)
        {
            Features = features;
            Label = label;
        }
    }
}
