# Fix Native Heap Corruption 0xC0000374

Masalah: aplikasi keluar dengan kode `0xc0000374`, biasanya tanpa managed exception C#.

Penyebab paling mungkin: resource native OpenCV `VideoCapture`/`Mat` dilepas (`Dispose`/`Release`) saat background camera loop masih menjalankan `Read()` atau operasi OpenCV lain. Ini bisa memicu heap corruption native.

Perbaikan:

- `RegisterViewModel` dan `LoginViewModel` sekarang menyimpan `_cameraLoopTask`.
- Stop kamera dilakukan dengan pola:
  1. cancel token,
  2. tunggu camera loop berhenti,
  3. baru reset state UI,
  4. `StopCamera()` dipanggil di `finally` milik camera loop.
- `CancellationTokenSource` tidak langsung di-dispose sebelum loop selesai.
- Snapshot registrasi tetap memakai clone frame agar tidak memakai `Mat` yang sudah disposed.

File yang diubah:

- `ViewModels/RegisterViewModel.cs`
- `ViewModels/LoginViewModel.cs`
