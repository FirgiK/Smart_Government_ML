using System;
using System.IO;
using Microsoft.ML;
using Microsoft.ML.Data;

namespace SmartTriageApp
{
    public class TriageInput
    {
        [LoadColumn(0)] public string? Label { get; set; }   
        [LoadColumn(1)] public string? Message { get; set; } 
    }

    public class TriagePrediction
    {
        [ColumnName("PredictedLabel")] public string? PredictedLabel { get; set; }
        public float[]? Score { get; set; } // Kita akan pakai ini untuk melihat Confidence Level
    }

    class Program
    {
        static void Main(string[] args)
        {
            // --- SETUP ---
            var mlContext = new MLContext(seed: 0);
            string dataPath = Path.Combine(Environment.CurrentDirectory, "triage_data.csv");

            Console.WriteLine("╔════════════════════════════════════════════════╗");
            Console.WriteLine("║   SMART GOV - SISTEM TRIASE PENGADUAN WARGA    ║");
            Console.WriteLine("╚════════════════════════════════════════════════╝");

            if (!File.Exists(dataPath))
            {
                Console.WriteLine("[ERROR] File data tidak ditemukan!");
                return;
            }

            // --- TRAINING PHASE ---
            Console.Write("[INIT] Memuat data dan melatih kecerdasan buatan...");
            
            var dataView = mlContext.Data.LoadFromTextFile<TriageInput>(dataPath, hasHeader: true, separatorChar: ',', allowQuoting: true);
            var splitData = mlContext.Data.TrainTestSplit(dataView, testFraction: 0.2);

            var pipeline = mlContext.Transforms.Conversion.MapValueToKey("Label") 
                .Append(mlContext.Transforms.Text.FeaturizeText("Features", "Message"))
                .Append(mlContext.MulticlassClassification.Trainers.SdcaMaximumEntropy("Label", "Features"))
                .Append(mlContext.Transforms.Conversion.MapKeyToValue("PredictedLabel"));

            var model = pipeline.Fit(splitData.TrainSet);
            var metrics = mlContext.MulticlassClassification.Evaluate(model.Transform(splitData.TestSet));
            
            Console.WriteLine(" SELESAI.");
            Console.WriteLine($"[INFO] Akurasi Model: {metrics.MacroAccuracy:P2}");
            Console.WriteLine("--------------------------------------------------");

            // --- INTERACTIVE LOOP ---
            var predictionEngine = mlContext.Model.CreatePredictionEngine<TriageInput, TriagePrediction>(model);

            Console.WriteLine("Instruksi:");
            Console.WriteLine("- Ketik laporan/pesan lalu tekan ENTER.");
            Console.WriteLine("- Ketik 'exit' atau 'keluar' untuk berhenti.");
            Console.WriteLine("--------------------------------------------------\n");

            while (true)
            {
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.Write("Masukan Laporan > ");
                Console.ResetColor();

                string? input = Console.ReadLine();

                // Cek kondisi keluar
                if (string.IsNullOrWhiteSpace(input)) continue;
                if (input.ToLower() == "exit" || input.ToLower() == "keluar") break;

                // Lakukan Prediksi
                var prediction = predictionEngine.Predict(new TriageInput { Message = input });

                // Tampilkan Hasil
                TampilkanHasil(prediction);
            }
        }

        static void TampilkanHasil(TriagePrediction result)
        {
            bool isValid = result.PredictedLabel == "ham";
            
            Console.Write("Analisis AI     > ");
            
            if (isValid)
            {
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("[DITERIMA] Laporan Valid -> Disposisi Dinas");
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("[DITOLAK] Terindikasi SPAM/HOAX -> Blokir");
            }
            
            
            Console.ResetColor();
            Console.WriteLine(); 
        }
    }
}