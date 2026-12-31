using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Threading.Tasks;
using AForge.Video;
using AForge.Video.DirectShow;
using ZXing;

namespace StockEase
{
    // Namespace ini diseragamkan ke StockEase agar konsisten dengan RootNamespace project.
	internal class BarcodeScanner : IDisposable
	{
		private VideoCaptureDevice videoSource;
		private BarcodeReader reader;
		private bool barcodeAlreadyDetected;
		private bool isStopping;
		private readonly object syncRoot = new object();

		public event Action<string> OnBarcodeDetected;
		public event Action<Bitmap> OnFrameReady;

		// Memulai kamera untuk pembacaan barcode.

		public void StartCamera(FilterInfo device)
		{
		    // Method ini menangani proses pembacaan barcode dari kamera.
		    // Resource kamera dan callback frame dikontrol agar tidak mengganggu UI WinForms.

			if (device == null)
			{
				throw new ArgumentNullException(nameof(device), "Camera device tidak boleh kosong.");
			}

			StopCamera();
			barcodeAlreadyDetected = false;

			videoSource = new VideoCaptureDevice(device.MonikerString);

			var cap = videoSource.VideoCapabilities
				.FirstOrDefault(x => x.FrameSize.Width == 640 && x.FrameSize.Height == 480);

			if (cap != null)
			{
				videoSource.VideoResolution = cap;
			}
			else
			{
				var fallback = videoSource.VideoCapabilities.LastOrDefault();
				if (fallback != null)
				{
					videoSource.VideoResolution = fallback;
				}
			}

			reader = new BarcodeReader
			{
				AutoRotate = true,
				Options = new ZXing.Common.DecodingOptions
				{
					TryHarder = true,
					PossibleFormats = new List<BarcodeFormat>
					{
						BarcodeFormat.CODE_128,
						BarcodeFormat.CODE_39,
						BarcodeFormat.CODE_93,
						BarcodeFormat.EAN_13,
						BarcodeFormat.EAN_8,
						BarcodeFormat.UPC_A,
						BarcodeFormat.UPC_E,
						BarcodeFormat.ITF,
						BarcodeFormat.QR_CODE
					}
				}
			};

			videoSource.NewFrame += VideoSource_NewFrame;
			videoSource.Start();
		}

		// Menghentikan kamera dan melepas event frame.

		public void StopCamera()
		{
		    // Method ini menangani proses pembacaan barcode dari kamera.
		    // Resource kamera dan callback frame dikontrol agar tidak mengganggu UI WinForms.

			VideoCaptureDevice source;

			lock (syncRoot)
			{
				if (isStopping)
				{
					return;
				}

				isStopping = true;
				source = videoSource;
				videoSource = null;
			}

			try
			{
				if (source != null)
				{
					source.NewFrame -= VideoSource_NewFrame;

					if (source.IsRunning)
					{
						source.SignalToStop();
						source.WaitForStop();
					}
				}
			}
			finally
			{
				lock (syncRoot)
				{
					isStopping = false;
				}
			}
		}

		// Memproses frame kamera dan mencoba membaca barcode.

		private void VideoSource_NewFrame(object sender, NewFrameEventArgs eventArgs)
		{
		    // Method ini menangani proses pembacaan barcode dari kamera.
		    // Resource kamera dan callback frame dikontrol agar tidak mengganggu UI WinForms.

			Bitmap decodedFrame = null;

			try
			{
				using (Bitmap originalFrame = (Bitmap)eventArgs.Frame.Clone())
				{
					decodedFrame = originalFrame.Width == 640 && originalFrame.Height == 480
						? (Bitmap)originalFrame.Clone()
						: new Bitmap(originalFrame, new Size(640, 480));
				}

				// Kirim frame preview ke PictureBox. Jangan dispose bitmap ini di sini
				// karena akan dipakai oleh PictureBox pada UI thread.
				OnFrameReady?.Invoke((Bitmap)decodedFrame.Clone());

				if (barcodeAlreadyDetected || reader == null)
				{
					return;
				}

				var result = reader.Decode(decodedFrame);

				if (result != null && !string.IsNullOrWhiteSpace(result.Text))
				{
					barcodeAlreadyDetected = true;
					string cleanCode = result.Text.Trim();

					OnBarcodeDetected?.Invoke(cleanCode);

					// Stop camera dari thread lain agar tidak deadlock dengan event NewFrame.
					Task.Run(() => StopCamera());
				}
			}
			catch (Exception ex)
			{
				Console.WriteLine(ex.Message);
			}
			finally
			{
				if (decodedFrame != null)
				{
					decodedFrame.Dispose();
				}
			}
		}

		//public Bitmap ConvertToGrayscale(Bitmap original)
		//{
		//	Bitmap newBitmap = new Bitmap(original.Width, original.Height);

		//	using (Graphics g = Graphics.FromImage(newBitmap))
		//	{
		//		var colorMatrix = new System.Drawing.Imaging.ColorMatrix(
		//			new float[][]
		//			{
		//				new float[] {0.3f, 0.3f, 0.3f, 0, 0},
		//				new float[] {0.59f,0.59f,0.59f,0,0},
		//				new float[] {0.11f,0.11f,0.11f,0,0},
		//				new float[] {0,0,0,1,0},
		//				new float[] {0,0,0,0,1}
		//			});

		//		var attributes = new System.Drawing.Imaging.ImageAttributes();
		//		attributes.SetColorMatrix(colorMatrix);

		//		g.DrawImage(original,
		//			new Rectangle(0, 0, original.Width, original.Height),
		//			0, 0, original.Width, original.Height,
		//			GraphicsUnit.Pixel,
		//			attributes);
		//	}

		//	return newBitmap;
		//}

		// Membersihkan resource kamera dan objek terkait.

		public void Dispose()
		{
		    // Method ini menangani proses pembacaan barcode dari kamera.
		    // Resource kamera dan callback frame dikontrol agar tidak mengganggu UI WinForms.

			StopCamera();
		}
	}
}
