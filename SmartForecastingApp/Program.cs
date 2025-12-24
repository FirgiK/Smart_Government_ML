using System;
using System.IO;
using System.Linq;
using Microsoft.ML;
using Microsoft.ML.Data;
using Microsoft.ML.Transforms.TimeSeries;

namespace SmartForecastingApp
{
    // Schema Data Input
    public class AduanData
    {
        [LoadColumn(0)] public DateTime Tanggal { get; set; }
        [LoadColumn(1)] public float JumlahAduan { get; set; }
    }


    public class AduanForecast
    {
        public float[]? ForecastedAduan { get; set; }
        public float[]? LowerBoundAduan { get; set; }
        public float[]? UpperBoundAduan { get; set; }  
    }

    class Program
    {
        static void Main(string[] args)
        {
            var mlContext = new MLContext(seed: 0);
            string dataPath = "history_pengaduan.csv";

            Console.WriteLine("=== SMART GOV: PREDIKSI BEBAN KERJA (Early Warning System) ===");

            if (!File.Exists(dataPath)) { Console.WriteLine("[ERROR] Data tidak ditemukan."); return; }

            // 1. Load Data
            var dataView = mlContext.Data.LoadFromTextFile<AduanData>(dataPath, hasHeader: true, separatorChar: ',');

            // 2. Pipeline Time Series (SSA)
            var pipeline = mlContext.Forecasting.ForecastBySsa(
                outputColumnName: "ForecastedAduan",
                inputColumnName: "JumlahAduan",
                windowSize: 7,        // Cari pola mingguan (7 hari)
                seriesLength: 30,     // Buffer data untuk analisis
                trainSize: 730,       // Total data latih (2 tahun)
                horizon: 7,           // Mau meramal berapa hari ke depan? (7 hari)
                confidenceLevel: 0.95f, 
                confidenceLowerBoundColumn: "LowerBoundAduan",
                confidenceUpperBoundColumn: "UpperBoundAduan");

            // 3. Training
            Console.Write("Melatih Model Time Series... ");
            var model = pipeline.Fit(dataView);
            Console.WriteLine("Done.\n");

            // 4. Prediksi (Forecasting)
            var forecastingEngine = model.CreateTimeSeriesEngine<AduanData, AduanForecast>(mlContext);
            var forecast = forecastingEngine.Predict();

            Console.WriteLine("--- RAMALAN MINGGU DEPAN ---");
            
            // Generate tanggal ke depan
            var nextDates = Enumerable.Range(1, 7).Select(i => DateTime.Now.AddDays(i)).ToArray();

            for (int i = 0; i < 7; i++)
            {
                float prediksi = forecast.ForecastedAduan[i];
                float max = forecast.UpperBoundAduan[i];
                string tanggal = nextDates[i].ToString("dd MMM yyyy");

                // Logika Alert Sistem
                string status = "[AMAN]";
                ConsoleColor color = ConsoleColor.Green;

                // Jika prediksi > 80 aduan/hari, warning!
                if (prediksi > 80) 
                { 
                    status = "[SIAGA 1] Tambah Staf!"; 
                    color = ConsoleColor.Red; 
                }
                else if (prediksi > 65)
                {
                    status = "[WASPADA]";
                    color = ConsoleColor.Yellow;
                }

                Console.ForegroundColor = color;
                Console.WriteLine($"{tanggal} : Prediksi {prediksi:F0} Aduan | Max {max:F0} | {status}");
                Console.ResetColor();
            }
            Console.WriteLine("\nSistem selesai memprediksi beban kerja dinas.");
        }
    }
}