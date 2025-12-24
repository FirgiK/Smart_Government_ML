using System;
using System.IO;
using Microsoft.ML;
using Microsoft.ML.Data;
using System.Linq;

namespace SmartClusteringApp
{
    public class InstansiData
    {
        [LoadColumn(2)] public float UmurInstansi { get; set; }
        [LoadColumn(3)] public float Anggaran_Milyar { get; set; }
        [LoadColumn(4)] public float Skor_Efektivitas { get; set; }
    }

    public class ClusterPrediction
    {
        [ColumnName("PredictedLabel")] public uint PredictedClusterId { get; set; }
        [ColumnName("Score")] public float[] Distances { get; set; }
    }

    class Program
    {
        static void Main(string[] args)
        {
            var mlContext = new MLContext(seed: 0);
            
            string dataPath = Path.Combine(Environment.CurrentDirectory, "instansi_data.csv");
            string outputPath = Path.Combine(Environment.CurrentDirectory, "laporan_analisis_zonasi.csv");

            Console.WriteLine("=== SMART GOV: ZONASI KINERJA BIROKRASI DAERAH ===");

            if (!File.Exists(dataPath))
            {
                Console.WriteLine($"[ERROR] File {dataPath} not found.");
                return;
            }

            // Load Data
            var dataView = mlContext.Data.LoadFromTextFile<InstansiData>(dataPath, hasHeader: true, separatorChar: ',');

            // Pipeline
            var pipeline = mlContext.Transforms.Concatenate("Features", "UmurInstansi", "Anggaran_Milyar", "Skor_Efektivitas")
                .Append(mlContext.Clustering.Trainers.KMeans(featureColumnName: "Features", numberOfClusters: 5));

            // Training
            Console.Write("Training Model... ");
            var model = pipeline.Fit(dataView);
            Console.WriteLine("Done.\n");

            // Evaluate
            var predictions = model.Transform(dataView);
            var metrics = mlContext.Clustering.Evaluate(predictions);
            
            var centroids = new VBuffer<float>[5];
            model.LastTransformer.Model.GetClusterCentroids(ref centroids, out var centroidCount);

            Console.WriteLine("--- ANALISIS ZONA ---");
            for (int i = 0; i < centroids.Length; i++)
            {
                var values = centroids[i].GetValues();
                float avgAnggaran = values[1]; 
                float avgSkor = values[2];     

                string label = "Zona Standar";
                if (avgAnggaran > 70 && avgSkor < 40) label = "ZONA MERAH (Boros & Tidak Efektif)";
                else if (avgAnggaran > 70 && avgSkor > 70) label = "ZONA EMAS (Kaya & Berprestasi)";
                else if (avgAnggaran < 40 && avgSkor > 60) label = "ZONA HIJAU (Efisien)";
                else if (avgAnggaran < 40 && avgSkor < 40) label = "ZONA PERLU BANTUAN";

                Console.WriteLine($"Cluster {i}: {label} | Anggaran: {avgAnggaran:F1}M | Skor: {avgSkor:F1}");
            }
            Console.WriteLine();

            // Simulation
            var predictor = mlContext.Model.CreatePredictionEngine<InstansiData, ClusterPrediction>(model);
            Console.WriteLine("--- SIMULASI AUDIT ---");
            
            CekAudit(predictor, 50, 130, 10, "Dinas Pekerjaan Umum X");
            CekAudit(predictor, 10, 20, 90, "Dinas Pendidikan Y");
        }

        static void CekAudit(PredictionEngine<InstansiData, ClusterPrediction> engine, float umur, float uang, float skor, string nama)
        {
            var input = new InstansiData { UmurInstansi = umur, Anggaran_Milyar = uang, Skor_Efektivitas = skor };
            var result = engine.Predict(input);
            
            Console.WriteLine($"Target: {nama}");
            Console.WriteLine($"Data  : Anggaran {uang}M | Skor {skor}");
            Console.WriteLine($"Hasil : Cluster {result.PredictedClusterId}");
            Console.WriteLine("-----------------------------------");
        }
    }
}