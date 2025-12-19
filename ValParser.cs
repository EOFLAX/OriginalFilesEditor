using System;
using System.IO;

namespace OriginalFilesEditor
{
    public static class ValParser
    {
        // fixed offsets for numeric parameters (found experimentally)
        private const int PmaxOffset = 33384; //186204
        private const int PQOffset = 33404;
        private const int KQOffset = 33408;
        private const int RatioOffset = 33596;
        private const int ROffset = 33600;
        private const int CyclesOffset = 33604;

        public static void Parse(string valFile, TestData data)
        {
            data.ValFilePath = valFile;
            byte[] bytes = File.ReadAllBytes(valFile);
            //data.Pmax = BitConverter.ToSingle(bytes, PmaxOffset);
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
    }
}