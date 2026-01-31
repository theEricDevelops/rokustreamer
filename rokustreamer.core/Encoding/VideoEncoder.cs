using System;
using System.Runtime.InteropServices;
using SharpGen.Videosoft.FFmpeg;

namespace Rokustreamer.Core.Encoding
{
    public class VideoEncoder : IDisposable
    {
        private IntPtr _encoderContext;
        private bool _hardwareAccelerated = true;

        public void Initialize(int width, int height, int bitrate = 5000000)
        {
            // Priority: Intel Quick Sync > NVIDIA NVENC > Software
            _encoderContext = FFmpegHelper.H264Initialize(
                width: width,
                height: height,
                bitrate: bitrate,
                preset: "ultrafast",  // Ultra-low latency
                tune: "zerolatency",
                hardware: _hardwareAccelerated
            );
        }
    }
}
