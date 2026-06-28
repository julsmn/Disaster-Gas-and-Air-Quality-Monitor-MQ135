# Face Recognition 1:1 Verification Patch

Patch ini mengubah verifikasi login wajah menjadi pendekatan 1:1 seperti contoh `face recognition.txt`:

1. Foto wajah user yang sedang login (`FaceImagePath`) dimuat sebagai referensi utama.
2. Sistem membuat recognizer LBPH sementara hanya dari wajah referensi user tersebut, plus augmentasi kecil: flip, brightness/contrast.
3. Kamera live mengambil wajah, menormalisasi pipeline grayscale + histogram equalization + resize.
4. Live face dibandingkan langsung ke referensi user login dengan threshold `DirectFaceMatchThreshold = 75.0`.
5. Akses hanya diterima setelah cocok `RequiredSuccessFrames = 4` frame berturut-turut.
6. UI menampilkan similarity wajah, bukan sekadar label model global.

File yang dimodifikasi:
- `Services/FaceRecognitionService.cs`
- `ViewModels/LoginViewModel.cs`
- `Views/LoginPage.xaml`

Catatan tuning:
- Jika wajah asli sering gagal: naikkan `DirectFaceMatchThreshold` ke 80-85.
- Jika wajah orang lain terlalu mudah lolos: turunkan ke 60-70.
- Pastikan foto registrasi diambil lurus, terang, dan hanya satu wajah.
