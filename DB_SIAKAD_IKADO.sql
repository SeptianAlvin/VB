CREATE DATABASE DB_SIAKAD_IKADO;
GO

-- Pastikan kita menggunakan database yang baru dibuat
USE DB_SIAKAD_IKADO;
GO

CREATE TABLE Master_Hari (
    ID_Hari INT PRIMARY KEY, -- Pakai angka (1-7) agar mudah diurutkan oleh sistem
    Nama_Hari VARCHAR(10) NOT NULL
);

-- ==========================================
-- 2. MEMBUAT TABEL MASTER LAINNYA
-- ==========================================
CREATE TABLE Master_Dosen (
    ID_Dosen VARCHAR(10) PRIMARY KEY,
    Nama_Dosen VARCHAR(100) NOT NULL
);

CREATE TABLE Master_Matkul (
    ID_Matkul VARCHAR(10) PRIMARY KEY,
    Nama_Matkul VARCHAR(100) NOT NULL
);

CREATE TABLE Master_Ruang (
    ID_Ruang VARCHAR(10) PRIMARY KEY,
    Nama_Ruang VARCHAR(50) NOT NULL
);

-- ==========================================
-- 3. MEMBUAT TABEL JADWAL DENGAN RELASI PENUH
-- ==========================================
CREATE TABLE Tabel_Jadwal (
    ID_Jadwal INT IDENTITY(1,1) PRIMARY KEY,
    
    -- Menyambungkan Jadwal dengan Tabel Hari
    ID_Hari INT FOREIGN KEY REFERENCES Master_Hari(ID_Hari),
    
    -- Memisahkan Jam agar algoritma dosenmu bisa berhitung: "Apakah Jam_Mulai > 18:00?"
    Jam_Mulai TIME NOT NULL,   
    Jam_Selesai TIME NOT NULL, 

    -- Menyambungkan dengan Master lainnya
    ID_Matkul VARCHAR(10) FOREIGN KEY REFERENCES Master_Matkul(ID_Matkul),
    ID_Dosen VARCHAR(10) FOREIGN KEY REFERENCES Master_Dosen(ID_Dosen),
    ID_Ruang VARCHAR(10) FOREIGN KEY REFERENCES Master_Ruang(ID_Ruang),
    
    Status_Kelas VARCHAR(20) NOT NULL
);
GO

-- ==========================================
-- 4. INSERT DATA MASTER UNTUK COMBOBOX ADMIN
-- ==========================================
-- Data Hari (Diurutkan secara logis 1-6)
INSERT INTO Master_Hari (ID_Hari, Nama_Hari) VALUES 
(1, 'Senin'),
(2, 'Selasa'),
(3, 'Rabu'),
(4, 'Kamis'),
(5, 'Jumat')
-- Data Dosen
INSERT INTO Master_Dosen (ID_Dosen, Nama_Dosen) VALUES 
('D001', 'Bpk. Gunawan, M.T'),
('D002', 'Ibu Melani, S.Kom'),
('D003', 'Bpk. Satria, M.Kom');

-- Data Mata Kuliah
INSERT INTO Master_Matkul (ID_Matkul, Nama_Matkul) VALUES 
('MK01', 'Arsitektur Komputer'),
('MK02', 'Pemrograman Web Dasar'),
('MK03', 'Bahasa Indonesia'),
('MK04', 'Pendidikan Kewarganegaraan (PKN)');

-- Data Ruang
INSERT INTO Master_Ruang (ID_Ruang, Nama_Ruang) VALUES 
('R001', 'Ruang Teori A'),
('L001', 'Lab Komputer 1');
GO

-- Data Dosen (Diperbanyak)
INSERT INTO Master_Dosen (ID_Dosen, Nama_Dosen) VALUES 
('D004', 'Ibu Diana, S.T'),
('D005', 'Bpk. Lukman, M.Hum'),
('D006', 'Bpk. Surya, M.Cs'),
('D007', 'Ibu Amelia, M.Kom'),
('D008', 'Bpk. Anton, M.T');

-- Data Mata Kuliah (Kaya akan topik Pemrograman & Jaringan)
INSERT INTO Master_Matkul (ID_Matkul, Nama_Matkul) VALUES 
('MK05', 'Jaringan Komputer & Subnetting'),
('MK06', 'Pemrograman Visual (VB.NET)'),
('MK07', 'Rekayasa Perangkat Lunak'),
('MK08', 'Administrasi Basis Data'),
('MK09', 'Framework Web Lanjut (Laravel)'),
('MK10', 'Praktikum Jaringan (Cisco)'),
('MK11', 'Kecerdasan Buatan'),
('MK12', 'Pemrograman Mobile');

-- Data Ruang (Diperbanyak)
INSERT INTO Master_Ruang (ID_Ruang, Nama_Ruang) VALUES 
('R002', 'Ruang Teori B'),
('R003', 'Ruang Teori C'),
('L002', 'Lab Komputer 2'),
('L003', 'Lab Jaringan & Hardware');
GO

INSERT INTO Tabel_Jadwal (ID_Hari, Jam_Mulai, Jam_Selesai, ID_Matkul, ID_Dosen, ID_Ruang, Status_Kelas) VALUES 
(1, '08:00:00', '10:30:00', 'MK01', 'D001', 'R001', 'Selesai'),
(1, '10:30:00', '13:00:00', 'MK08', 'D003', 'L001', 'Mulai'),
(1, '13:00:00', '15:30:00', 'MK07', 'D007', 'R002', 'Terjadwal'),
(1, '18:00:00', '19:40:00', 'MK04', 'D001', 'R001', 'Terjadwal');

-- Jadwal Hari Selasa
INSERT INTO Tabel_Jadwal (ID_Hari, Jam_Mulai, Jam_Selesai, ID_Matkul, ID_Dosen, ID_Ruang, Status_Kelas) VALUES 
(2, '08:00:00', '10:30:00', 'MK02', 'D002', 'L001', 'Terjadwal'),
(2, '10:30:00', '13:00:00', 'MK05', 'D004', 'R003', 'Terjadwal'),
(2, '13:00:00', '15:30:00', 'MK11', 'D006', 'L002', 'Terjadwal'),
(2, '15:30:00', '18:00:00', 'MK10', 'D004', 'L003', 'Terjadwal');

-- Jadwal Hari Rabu
INSERT INTO Tabel_Jadwal (ID_Hari, Jam_Mulai, Jam_Selesai, ID_Matkul, ID_Dosen, ID_Ruang, Status_Kelas) VALUES 
(3, '08:00:00', '10:30:00', 'MK06', 'D008', 'L001', 'Terjadwal'),
(3, '10:30:00', '13:00:00', 'MK09', 'D002', 'L002', 'Terjadwal'),
(3, '18:00:00', '20:30:00', 'MK12', 'D008', 'L001', 'Terjadwal');
GO

USE DB_SIAKAD_IKADO;
GO

-- ==========================================
-- TAMBAHAN JADWAL HARI SENIN - RABU (Mengisi Jam Kosong)
-- ==========================================
INSERT INTO Tabel_Jadwal (ID_Hari, Jam_Mulai, Jam_Selesai, ID_Matkul, ID_Dosen, ID_Ruang, Status_Kelas) VALUES 
(1, '08:00:00', '10:30:00', 'MK03', 'D005', 'R002', 'Selesai'),
(1, '13:00:00', '15:30:00', 'MK06', 'D008', 'L002', 'Terjadwal'),
(1, '15:30:00', '18:00:00', 'MK11', 'D006', 'L001', 'Terjadwal'),
(2, '08:00:00', '10:30:00', 'MK04', 'D001', 'R001', 'Selesai'),
(2, '18:00:00', '20:30:00', 'MK09', 'D002', 'L001', 'Terjadwal'),
(3, '13:00:00', '15:30:00', 'MK05', 'D004', 'R001', 'Terjadwal'),
(3, '15:30:00', '18:00:00', 'MK07', 'D007', 'R002', 'Terjadwal');
GO

-- ==========================================
-- INSERT JADWAL PADAT HARI KAMIS (ID_Hari = 4)
-- ==========================================
INSERT INTO Tabel_Jadwal (ID_Hari, Jam_Mulai, Jam_Selesai, ID_Matkul, ID_Dosen, ID_Ruang, Status_Kelas) VALUES 
(4, '08:00:00', '10:30:00', 'MK01', 'D001', 'R002', 'Terjadwal'),
(4, '08:00:00', '10:30:00', 'MK03', 'D005', 'R001', 'Terjadwal'),
(4, '10:30:00', '13:00:00', 'MK05', 'D004', 'L003', 'Terjadwal'),
(4, '13:00:00', '15:30:00', 'MK07', 'D007', 'R003', 'Terjadwal'),
(4, '15:30:00', '18:00:00', 'MK11', 'D006', 'L002', 'Terjadwal'),
(4, '18:00:00', '20:30:00', 'MK12', 'D008', 'L001', 'Terjadwal');
GO

-- ==========================================
-- INSERT JADWAL PADAT HARI JUMAT (ID_Hari = 5)
-- ==========================================
INSERT INTO Tabel_Jadwal (ID_Hari, Jam_Mulai, Jam_Selesai, ID_Matkul, ID_Dosen, ID_Ruang, Status_Kelas) VALUES 
(5, '08:00:00', '10:30:00', 'MK02', 'D002', 'L001', 'Terjadwal'),
(5, '08:00:00', '09:40:00', 'MK04', 'D001', 'R001', 'Terjadwal'),
(5, '10:30:00', '13:00:00', 'MK09', 'D002', 'L002', 'Terjadwal'),
(5, '13:00:00', '15:30:00', 'MK10', 'D004', 'L003', 'Terjadwal'),
(5, '15:30:00', '18:00:00', 'MK06', 'D008', 'L001', 'Terjadwal'),
(5, '18:00:00', '20:30:00', 'MK08', 'D003', 'L002', 'Terjadwal');
GO

USE DB_SIAKAD_IKADO;
GO

-- ==========================================
-- 1. VIEW UNTUK MAIN FORM (LAYAR TV)
-- ==========================================
-- Deskripsi: Menggabungkan data master dan memformat jam agar enak dibaca mahasiswa
CREATE VIEW VW_Tampil_Jadwal_TV AS
SELECT 
    H.Nama_Hari AS Hari,
    -- CONVERT(VARCHAR(5), ..., 108) memotong detik, mengubah '08:00:00' jadi '08:00'
    CONVERT(VARCHAR(5), J.Jam_Mulai, 108) + ' - ' + CONVERT(VARCHAR(5), J.Jam_Selesai, 108) AS Jam,
    M.Nama_Matkul AS Matkul,
    D.Nama_Dosen AS Dosen,
    R.Nama_Ruang AS Ruang,
    J.Status_Kelas AS Status
FROM Tabel_Jadwal J
JOIN Master_Hari H ON J.ID_Hari = H.ID_Hari
JOIN Master_Matkul M ON J.ID_Matkul = M.ID_Matkul
JOIN Master_Dosen D ON J.ID_Dosen = D.ID_Dosen
JOIN Master_Ruang R ON J.ID_Ruang = R.ID_Ruang;
GO

-- ==========================================
-- 2. VIEW UNTUK ADMIN FORM (PANEL KELOLA)
-- ==========================================
-- Deskripsi: Menampilkan ID_Jadwal dan memisah jam mulai/selesai untuk di-edit
CREATE VIEW VW_Kelola_Jadwal_Admin AS
SELECT 
    J.ID_Jadwal, 
    H.Nama_Hari AS Hari,
    CONVERT(VARCHAR(5), J.Jam_Mulai, 108) AS Jam_Mulai,
    CONVERT(VARCHAR(5), J.Jam_Selesai, 108) AS Jam_Selesai,
    M.Nama_Matkul AS Matkul,
    D.Nama_Dosen AS Dosen,
    R.Nama_Ruang AS Ruang,
    J.Status_Kelas AS Status
FROM Tabel_Jadwal J
JOIN Master_Hari H ON J.ID_Hari = H.ID_Hari
JOIN Master_Matkul M ON J.ID_Matkul = M.ID_Matkul
JOIN Master_Dosen D ON J.ID_Dosen = D.ID_Dosen
JOIN Master_Ruang R ON J.ID_Ruang = R.ID_Ruang;
GO

-- ==========================================
-- TAMBAHAN DATA DUMMY EKSTRA: KHUSUS HARI SENIN
-- ==========================================
INSERT INTO Tabel_Jadwal (ID_Hari, Jam_Mulai, Jam_Selesai, ID_Matkul, ID_Dosen, ID_Ruang, Status_Kelas) VALUES 
-- Kelas Pagi (Sudah Selesai)
(1, '08:00:00', '10:30:00', 'MK02', 'D002', 'L003', 'Selesai'),
(1, '08:00:00', '09:40:00', 'MK04', 'D001', 'R003', 'Selesai'),

-- Kelas Siang (Sedang Mulai)
(1, '10:30:00', '13:00:00', 'MK10', 'D004', 'L002', 'Mulai'),
(1, '10:30:00', '13:00:00', 'MK12', 'D008', 'R003', 'Mulai'),
(1, '10:30:00', '12:10:00', 'MK03', 'D005', 'R001', 'Mulai'),

-- Kelas Sore (Terjadwal)
(1, '13:00:00', '15:30:00', 'MK05', 'D004', 'L003', 'Terjadwal'),
(1, '13:00:00', '14:40:00', 'MK03', 'D005', 'R001', 'Terjadwal'),
(1, '15:30:00', '18:00:00', 'MK09', 'D002', 'L002', 'Terjadwal'),
(1, '15:30:00', '18:00:00', 'MK08', 'D003', 'L003', 'Terjadwal'),

-- Kelas Malam (Terjadwal)
(1, '18:00:00', '20:30:00', 'MK06', 'D008', 'L003', 'Terjadwal'),
(1, '18:00:00', '20:30:00', 'MK07', 'D007', 'R003', 'Terjadwal'),
(1, '18:00:00', '20:30:00', 'MK11', 'D006', 'L002', 'Terjadwal');
GO