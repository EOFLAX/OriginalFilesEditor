using System;
using System.Collections.Generic;
using System.IO;

namespace OriginalFilesEditor
{
    public static class MvlParser
    {
        private const int PmaxOffset = 33384; //186204; //186204 33384
        private const int PQOffset = 33404;
        private const int KQOffset = 33408;
        private const int RatioOffset = 33596;
        private const int ROffset = 33600;
        private const int CyclesOffset = 33604;

        public static void Parse(string valFile, TestData data)
        {
            data.ValFilePath = valFile;
            byte[] bytes = File.ReadAllBytes(valFile);
            data.Pmax = BitConverter.ToSingle(bytes, PmaxOffset);
            data.PQ = BitConverter.ToSingle(bytes, PQOffset);
            data.KQ = BitConverter.ToSingle(bytes, KQOffset);
            data.Ratio = BitConverter.ToSingle(bytes, RatioOffset);
            data.R = BitConverter.ToSingle(bytes, ROffset);
            data.Cycles = BitConverter.ToSingle(bytes, CyclesOffset);
            data.ValPmaxOffset = PmaxOffset;
            data.ValPQOffset = PQOffset;
            data.ValKQOffset = KQOffset;
            data.ValRatioOffset = RatioOffset;
            data.ValROffset = ROffset;
            data.ValCyclesOffset = CyclesOffset;
        }

        public static void Write(TestData data)
        {
            if (data.ValFilePath == null)
                return;
            byte[] bytes = File.ReadAllBytes(data.ValFilePath);
            // Write floats back
            Buffer.BlockCopy(BitConverter.GetBytes(data.Pmax), 0, bytes, data.ValPmaxOffset, 4);
            Buffer.BlockCopy(BitConverter.GetBytes(data.PQ), 0, bytes, data.ValPQOffset, 4);
            Buffer.BlockCopy(BitConverter.GetBytes(data.KQ), 0, bytes, data.ValKQOffset, 4);
            Buffer.BlockCopy(BitConverter.GetBytes(data.Ratio), 0, bytes, data.ValRatioOffset, 4);
            Buffer.BlockCopy(BitConverter.GetBytes(data.R), 0, bytes, data.ValROffset, 4);
            Buffer.BlockCopy(BitConverter.GetBytes(data.Cycles), 0, bytes, data.ValCyclesOffset, 4);
            // Backup original
            string backup = data.ValFilePath + ".bak";
            if (!File.Exists(backup))
                File.Copy(data.ValFilePath, backup);
            File.WriteAllBytes(data.ValFilePath, bytes);
        }

        /// <summary>
        /// Parses the .mvl file to extract the longest contiguous run of 32-bit floats
        /// that appear to contain the force series. The run is determined by selecting
        /// the longest sequence of non-zero, non-NaN floats. This is a heuristic
        /// based on observed file structure.
        /// </summary>
        /// 
        public static void ParseForceSeries(string mvlFile, TestData data)
        {
            data.MvlFilePath = mvlFile;
            byte[] bytes = File.ReadAllBytes(mvlFile);
            int floatCount = bytes.Length / 4;
            float[] floats = new float[floatCount];
            Buffer.BlockCopy(bytes, 0, floats, 0, bytes.Length & ~3);
            int bestStart = -1;
            int bestLength = 0;
            int currentStart = -1;
            int currentLength = 0;
            for (int i = 0; i < floats.Length; i++)
            {
                float v = floats[i];
                // consider valid if finite and not extremely small/zero
                if (!float.IsNaN(v) && !float.IsInfinity(v) && Math.Abs(v) > 0.001f)
                {
                    if (currentStart < 0)
                    {
                        currentStart = i;
                        currentLength = 1;
                    }
                    else
                    {
                        currentLength++;
                    }
                }
                else
                {
                    if (currentLength > bestLength)
                    {
                        bestStart = currentStart;
                        bestLength = currentLength;
                    }
                    currentStart = -1;
                    currentLength = 0;
                }
            }
            // check final run
            if (currentLength > bestLength)
            {
                bestStart = currentStart;
                bestLength = currentLength;
            }
            if (bestStart >= 0 && bestLength > 0)
            {
                data.MvlForceOffset = bestStart * 4;
                data.ForceSeries = new List<float>(bestLength);
                for (int i = 0; i < bestLength; i++)
                {
                    data.ForceSeries.Add(floats[bestStart + i]);
                }
            }
        }

        public static void WriteForceSeries(TestData data)
        {
            if (data.MvlFilePath == null || data.ForceSeries == null || data.ForceSeries.Count == 0)
                return;
            byte[] bytes = File.ReadAllBytes(data.MvlFilePath);
            int totalBytes = data.ForceSeries.Count * 4;
            // ensure we don't overflow
            if (data.MvlForceOffset + totalBytes > bytes.Length)
                return;
            for (int i = 0; i < data.ForceSeries.Count; i++)
            {
                byte[] b = BitConverter.GetBytes(data.ForceSeries[i]);
                Buffer.BlockCopy(b, 0, bytes, data.MvlForceOffset + i * 4, 4);
            }
            string backup = data.MvlFilePath + ".bak";
            if (!File.Exists(backup))
                File.Copy(data.MvlFilePath, backup);
            File.WriteAllBytes(data.MvlFilePath, bytes);
        }
    }
}