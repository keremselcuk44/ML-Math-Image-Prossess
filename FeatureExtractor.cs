using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.Linq;

namespace MLImageClassifier
{
    /// <summary>
    /// Görüntü işleme işlemlerini ve görüntülerden özellik çıkarmayı yönetir.
    /// </summary>
    public class FeatureExtractor
    {
        /// <summary>
        /// Standart parlaklık formülü kullanarak renkli bir görüntüyü gri tonlamaya dönüştürür.
        /// Formül: Gri = 0.299*R + 0.587*G + 0.114*B
        /// </summary>
        /// <param name="originalImage">Orijinal renkli görüntü</param>
        /// <returns>Görüntünün gri tonlama versiyonu</returns>
        public static Bitmap ConvertToGrayscale(Bitmap originalImage)
        {
            Bitmap grayscaleImage = new Bitmap(originalImage.Width, originalImage.Height);

            for (int x = 0; x < originalImage.Width; x++)
            {
                for (int y = 0; y < originalImage.Height; y++)
                {
                    Color pixel = originalImage.GetPixel(x, y);
                    // Standart ağırlıklar kullanarak parlaklığı hesapla
                    int grayValue = (int)(0.299 * pixel.R + 0.587 * pixel.G + 0.114 * pixel.B);
                    Color grayColor = Color.FromArgb(grayValue, grayValue, grayValue);
                    grayscaleImage.SetPixel(x, y, grayColor);
                }
            }

            return grayscaleImage;
        }

        /// <summary>
        /// Gri tonlamalı bir görüntüye ikili eşikleme uygular.
        /// Eşiğin üstündeki pikseller beyaz (255), altındakiler siyah (0) olur.
        /// </summary>
        /// <param name="grayscaleImage">Gri tonlamalı görüntü</param>
        /// <param name="threshold">Eşik değeri (0-255)</param>
        /// <returns>Eşiklenmiş ikili görüntü</returns>
        public static Bitmap ApplyThreshold(Bitmap grayscaleImage, int threshold = 128)
        {
            Bitmap thresholdedImage = new Bitmap(grayscaleImage.Width, grayscaleImage.Height);

            for (int x = 0; x < grayscaleImage.Width; x++)
            {
                for (int y = 0; y < grayscaleImage.Height; y++)
                {
                    Color pixel = grayscaleImage.GetPixel(x, y);
                    int grayValue = pixel.R; // In grayscale, R=G=B
                    int newValue = grayValue > threshold ? 255 : 0;
                    Color newColor = Color.FromArgb(newValue, newValue, newValue);
                    thresholdedImage.SetPixel(x, y, newColor);
                }
            }

            return thresholdedImage;
        }

        /// <summary>
        /// Gri tonlamalı bir görüntüde kenarları algılamak için Sobel kenar algılamayı uygular.
        /// Yatay ve dikey gradyanlar için Sobel çekirdekleriyle konvolüsyon kullanır.
        /// </summary>
        /// <param name="grayscaleImage">Gri tonlamalı görüntü</param>
        /// <returns>Kenarları vurgulayan bir görüntü</returns>
        public static Bitmap ApplyEdgeDetection(Bitmap grayscaleImage)
        {
            Bitmap edgeImage = new Bitmap(grayscaleImage.Width, grayscaleImage.Height);

            // Kenar algılama için Sobel çekirdekleri
            int[,] sobelX = { { -1, 0, 1 }, { -2, 0, 2 }, { -1, 0, 1 } };
            int[,] sobelY = { { -1, -2, -1 }, { 0, 0, 0 }, { 1, 2, 1 } };

            for (int x = 1; x < grayscaleImage.Width - 1; x++)
            {
                for (int y = 1; y < grayscaleImage.Height - 1; y++)
                {
                    // Sobel operatörleri kullanarak gradyanları hesapla
                    int gx = 0, gy = 0;

                    for (int i = -1; i <= 1; i++)
                    {
                        for (int j = -1; j <= 1; j++)
                        {
                            Color pixel = grayscaleImage.GetPixel(x + i, y + j);
                            int grayValue = pixel.R;
                            gx += grayValue * sobelX[i + 1, j + 1];
                            gy += grayValue * sobelY[i + 1, j + 1];
                        }
                    }

                    // Gradyanın büyüklüğünü hesapla
                    int magnitude = (int)Math.Sqrt(gx * gx + gy * gy);
                    // 0-255 aralığına sınırla
                    magnitude = Math.Min(255, Math.Max(0, magnitude));
                    Color edgeColor = Color.FromArgb(magnitude, magnitude, magnitude);
                    edgeImage.SetPixel(x, y, edgeColor);
                }
            }

            // Kenar piksellerini doldur (kenar algılama orada uygulanamaz)
            for (int x = 0; x < edgeImage.Width; x++)
            {
                edgeImage.SetPixel(x, 0, Color.Black);
                edgeImage.SetPixel(x, edgeImage.Height - 1, Color.Black);
            }
            for (int y = 0; y < edgeImage.Height; y++)
            {
                edgeImage.SetPixel(0, y, Color.Black);
                edgeImage.SetPixel(edgeImage.Width - 1, y, Color.Black);
            }

            return edgeImage;
        }

        /// <summary>
        /// İşlenmiş bir görüntüden sayısal özellikler çıkarır.
        /// Özellikler: ortalama parlaklık, standart sapma, histogram özellikleri ve kenar sayısı.
        /// </summary>
        /// <param name="processedImage">İşlenmiş (gri tonlama/eşiklenmiş/kenar) görüntü</param>
        /// <param name="edgeImage">Kenar sayısı özelliği için isteğe bağlı kenar algılanmış görüntü</param>
        /// <returns>Sayısal özellikler dizisi</returns>
        public static double[] ExtractFeatures(Bitmap processedImage, Bitmap edgeImage = null)
        {
            int width = processedImage.Width;
            int height = processedImage.Height;
            int totalPixels = width * height;

            // Özellik 1: Ortalama parlaklık (ortalama piksel değeri)
            double sum = 0;
            for (int x = 0; x < width; x++)
            {
                for (int y = 0; y < height; y++)
                {
                    Color pixel = processedImage.GetPixel(x, y);
                    sum += pixel.R; // Gri tonlamada R=G=B
                }
            }
            double averageBrightness = sum / totalPixels;

            // Özellik 2: Piksel değerlerinin standart sapması
            double variance = 0;
            for (int x = 0; x < width; x++)
            {
                for (int y = 0; y < height; y++)
                {
                    Color pixel = processedImage.GetPixel(x, y);
                    double diff = pixel.R - averageBrightness;
                    variance += diff * diff;
                }
            }
            double standardDeviation = Math.Sqrt(variance / totalPixels);

            // Özellik 3-5: Histogram özellikleri (farklı yoğunluk aralıklarındaki piksel sayısı)
            int darkPixels = 0;      // 0-85 (düşük yoğunluk)
            int midPixels = 0;       // 86-170 (orta yoğunluk)
            int brightPixels = 0;    // 171-255 (yüksek yoğunluk)

            for (int x = 0; x < width; x++)
            {
                for (int y = 0; y < height; y++)
                {
                    Color pixel = processedImage.GetPixel(x, y);
                    int intensity = pixel.R;
                    if (intensity <= 85)
                        darkPixels++;
                    else if (intensity <= 170)
                        midPixels++;
                    else
                        brightPixels++;
                }
            }

            // Histogram özelliklerini yüzdelere normalize et
            double darkPercentage = (double)darkPixels / totalPixels * 100.0;
            double midPercentage = (double)midPixels / totalPixels * 100.0;
            double brightPercentage = (double)brightPixels / totalPixels * 100.0;

            // Özellik 6: Kenar sayısı (kenar görüntüsü sağlanmışsa)
            double edgeCount = 0;
            if (edgeImage != null)
            {
                int edgeThreshold = 50; // Bu değerin üstündeki pikseller kenar olarak kabul edilir
                for (int x = 0; x < edgeImage.Width; x++)
                {
                    for (int y = 0; y < edgeImage.Height; y++)
                    {
                        Color pixel = edgeImage.GetPixel(x, y);
                        if (pixel.R > edgeThreshold)
                            edgeCount++;
                    }
                }
                // Kenar sayısını yüzdeye normalize et
                edgeCount = (edgeCount / (edgeImage.Width * edgeImage.Height)) * 100.0;
            }

            // Özellik vektörünü döndür: [ortalamaParlaklık, standartSapma, koyu%, orta%, aydınlık%, kenar%]
            return new double[]
            {
                averageBrightness,
                standardDeviation,
                darkPercentage,
                midPercentage,
                brightPercentage,
                edgeCount
            };
        }

        /// <summary>
        /// Görüntüleme amaçlı özellik adlarını alır.
        /// </summary>
        /// <returns>Özellik adları dizisi</returns>
        public static string[] GetFeatureNames()
        {
            return new string[]
            {
                "Ortalama Parlaklık",
                "Standart Sapma",
                "Koyu Piksel %",
                "Orta Piksel %",
                "Aydınlık Piksel %",
                "Kenar Piksel %"
            };
        }
    }
}

