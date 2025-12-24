import random
import csv

# Konfigurasi
JUMLAH_DATA = 1200 

# Komponen Valid (HAM)
ham_prefixes = [
    "Lapor pak,", "Mohon info,", "Tolong segera ditindak,", "Yth Dinas terkait,", "Selamat siang,", 
    "Izin melaporkan,", "Pak Bupati,", "Keluhan warga:", "Urgensi:", "Mohon perhatinnya,", 
    "Pak Camat,", "Admin lapor,", "Mohon bantuannya,"
]
ham_topics = [
    "jalan berlubang parah di", "lampu penerangan mati total di", "sampah menumpuk bau busuk di", 
    "saluran air mampet menyebabkan banjir di", "pelayanan KTP sangat lambat di", 
    "antrian puskesmas tidak teratur di", "jembatan gantung mau putus di", "sekolah atapnya bocor di",
    "ada pungli parkir liar di", "pipa air PDAM bocor di", "kabel listrik menjuntai bahaya di",
    "trotoar rusak membahayakan pejalan kaki di", "jalan macet total akibat pasar tumpah di"
]
ham_locations = [
    "Kecamatan Sukamaju", "Desa Bojong", "Kelurahan Melati", "Pasar Minggu", "Jalan Merdeka",
    "depan kantor Camat", "RW 05", "dekat SD Inpres", "simpang lima", "area alun-alun",
    "Jalan Sudirman", "Komplek Griya", "Desa Sukamiskin", "Kelurahan Dago"
]
ham_suffixes = [
    "mohon segera diperbaiki.", "sangat mengganggu aktivitas.", "berbahaya bagi pengendara.", 
    "sudah 3 hari tidak ada respon.", "tolong ditinjau lokasi.", "terima kasih.", 
    "harap ditindaklanjuti.", "warga sudah resah.", "mohon atensinya pak.", "segera ya pak."
]

# Komponen Penipuan/Spam (SPAM)
spam_prefixes = [
    "SELAMAT!", "INFO RESMI:", "DANA KAGET:", "URGENT!", "BURUAN KLAIM!", 
    "Hanya hari ini,", "Spesial untuk Anda,", "Pemberitahuan Pemenang,", "Transfer segera,",
    "ALERT:", "PERINGATAN:", "Awas hangus,"
]
spam_bodies = [
    "nomor anda terpilih mendapatkan hadiah", "pinjaman online bunga 0% cair cepat", 
    "situs slot gacor pasti maxwin", "kuota gratis 50GB semua operator", 
    "transfer uang anda ke rekening aman", "lunasi hutang anda sekarang juga",
    "dapatkan iPhone 14 Pro cuma-cuma", "lowongan kerja gaji 20jt tanpa tes",
    "robot trading anti rugi profit harian", "shopee pay gratis klaim sekarang",
    "hadiah uang tunai 100jt tanpa potongan"
]
spam_actions = [
    "klik link di bio.", "hubungi WhatsApp kami.", "balas SMS ini.", "cek sekarang juga.",
    "sebelum hangus.", "syarat dan ketentuan berlaku.", "jangan lewatkan kesempatan ini.",
    "info lengkap klik bit.ly/hadiah", "hubungi 08123456789."
]

data = []

print(f"generate {JUMLAH_DATA} data dummy...")

# Generate Loop
for _ in range(JUMLAH_DATA):
    # Kita acak: 60% Valid, 40% Spam (Biar lebih realistis)
    if random.random() > 0.4:
        # Generate Ham (Valid)
        text = f"{random.choice(ham_prefixes)} {random.choice(ham_topics)} {random.choice(ham_locations)} {random.choice(ham_suffixes)}"
        data.append(["ham", text])
    else:
        # Generate Spam (Hoax)
        # Tambahkan angka acak biar terlihat beda-beda tiap spam
        code = random.randint(100,999)
        text = f"{random.choice(spam_prefixes)} {random.choice(spam_bodies)} {random.choice(spam_actions)} Kode: {code}"
        data.append(["spam", text])

# Simpan ke CSV
filename = "triage_data.csv"
try:
    with open(filename, mode='w', newline='', encoding='utf-8') as file:
        writer = csv.writer(file)
        writer.writerow(["Label", "Message"]) # Header Wajib
        writer.writerows(data)
    print(f"Complete! Data tersimpan di {filename}")
except Exception as e:
    print(f"GAGAL: {e}")