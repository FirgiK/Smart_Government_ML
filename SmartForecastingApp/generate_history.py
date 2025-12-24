import csv
import random
from datetime import datetime, timedelta
import math

FILENAME = "history_pengaduan.csv"
START_DATE = datetime(2023, 1, 1)
DAYS = 365 * 2 # 2 Tahun data

data = []

print(f"Generating {DAYS}")

for i in range(DAYS):
    current_date = START_DATE + timedelta(days=i)
    date_str = current_date.strftime("%Y-%m-%d")
    
    trend = i * 0.05 
    
    weekly_pattern = math.sin(i * (2 * math.pi / 7)) * 10
    
    noise = random.randint(-5, 15)
    
    base = 50
    
    total = base + trend + weekly_pattern + noise
    if total < 0: total = 0
    
    data.append([date_str, round(total)])

with open(FILENAME, mode='w', newline='') as file:
    writer = csv.writer(file)
    writer.writerow(["Tanggal", "JumlahAduan"])
    writer.writerows(data)

print(f"Done")