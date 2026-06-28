# Face Registration Crash Fix

Masalah: `ObjectDisposedException: Cannot access a disposed object. Object name: 'OpenCvSharp.Mat'` saat tombol **Daftar Sekarang** ditekan.

Penyebab: background camera loop terus mengganti dan membuang (`Dispose`) `_latestSourceFrame` ketika UI thread sedang memakai frame yang sama untuk proses crop wajah.

Perbaikan:

1. `ViewModels/RegisterViewModel.cs`
   - Menambahkan `_latestFrameLock`.
   - Register mengambil clone/snapshot frame terlebih dahulu di dalam lock.
   - Camera loop mengganti `_latestSourceFrame` di dalam lock.
   - `StopCameraPreview()` membuang snapshot frame di dalam lock.

2. `Services/FaceRecognitionService.cs`
   - `CropFace()` dibuat lebih aman terhadap `null`, service disposed, `ObjectDisposedException`, dan `OpenCVException`.

Catatan: belum dikompilasi di environment ini karena `dotnet` CLI tidak tersedia. Silakan test di Visual Studio Windows Machine.
