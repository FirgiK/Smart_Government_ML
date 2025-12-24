import pandas as pd
import os

input_file = 'Mall_Customers.csv'
output_file = 'instansi_data.csv'

if not os.path.exists(input_file):
    print(f"ERROR: File {input_file} not found.")
    exit()

df = pd.read_csv(input_file)

# Re-branding columns
df = df.rename(columns={
    'CustomerID': 'ID_Instansi',
    'Gender': 'Tipe_Wilayah',
    'Age': 'UmurInstansi',
    'Annual Income (k$)': 'Anggaran_Milyar',
    'Spending Score (1-100)': 'Skor_Efektivitas'
})

df.to_csv(output_file, index=False)
print(f"SUCCESS! Data saved to '{output_file}'")
print(df.head())