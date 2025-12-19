using System;
using System.Collections.Generic;
using System.IO;

namespace OriginalFilesEditor
{
    /// <summary>
    /// Placeholder for parsing .cov files. For now, this class does not implement parsing logic.
    /// </summary>
    public static class CovParser
    {
        public static void Parse(string covFile, TestData data)
        {
            data.CovFilePath = covFile;
            if (!File.Exists(covFile)) return;
            byte[] bytes = File.ReadAllBytes(covFile);
            int floatCount = bytes.Length / 4;
            float[] floats = new float[floatCount];
            Buffer.BlockCopy(bytes, 0, floats, 0, floatCount * 4);
            // find continuous segments where values appear within a plausible elongation range
            // we treat values between 0 and 10 as potential mm values
            var segments = new List<Tuple<int, int>>();
            int currentStart = -1;
            int currentLen = 0;
            for (int i = 0; i < floatCount; i++)
            {
                float v = floats[i];
                bool valid = !float.IsNaN(v) && !float.IsInfinity(v) && v > 0.0001f && v < 10f;
                if (valid)
                {
                    if (currentStart < 0)
                    {
                        currentStart = i;
                        currentLen = 1;
                    }
                    else
                    {
                        currentLen++;
                    }
                }
                else
                {
                    if (currentStart >= 0 && currentLen > 20)
                    {
                        segments.Add(Tuple.Create(currentStart, currentLen));
                    }
                    currentStart = -1;
                    currentLen = 0;
                }
            }
            if (currentStart >= 0 && currentLen > 20)
            {
                segments.Add(Tuple.Create(currentStart, currentLen));
            }
            if (segments.Count == 0)
                return;
            // sort by length descending
            segments.Sort((a, b) => b.Item2.CompareTo(a.Item2));
            // choose the second largest segment if there are at least two; else choose the largest
            Tuple<int,int> chosen;
            if (segments.Count >= 2)
            {
                chosen = segments[1];
            }
            else
            {
                chosen = segments[0];
            }
            data.CovExtensionOffset = chosen.Item1 * 4;
            // copy floats from chosen segment
            data.ExtensionSeries = new List<float>(chosen.Item2);
            for (int i = 0; i < chosen.Item2; i++)
            {
                data.ExtensionSeries.Add(floats[chosen.Item1 + i]);
            }
        }

        public static void Write(TestData data)
        {
            if (data.CovFilePath == null || data.ExtensionSeries == null || data.ExtensionSeries.Count == 0)
                return;
            byte[] bytes = File.ReadAllBytes(data.CovFilePath);
            int totalBytes = data.ExtensionSeries.Count * 4;
            if (data.CovExtensionOffset + totalBytes > bytes.Length)
                return;
            for (int i = 0; i < data.ExtensionSeries.Count; i++)
            {
                byte[] b = BitConverter.GetBytes(data.ExtensionSeries[i]);
                Buffer.BlockCopy(b, 0, bytes, data.CovExtensionOffset + i * 4, 4);
            }
            string backup = data.CovFilePath + ".bak";
            if (!File.Exists(backup))
                File.Copy(data.CovFilePath, backup);
            File.WriteAllBytes(data.CovFilePath, bytes);
        }
    }
}