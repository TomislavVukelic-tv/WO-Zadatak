namespace WO_Zadatak.Utilities
{
    public sealed class LCG
    {
        private const uint LcgMultiplier = 1664525;
        private const uint LcgIncrement = 1013904223;

        private static uint _seed = unchecked((uint)(DateTimeOffset.UtcNow.ToUnixTimeMilliseconds() ^ (long)(Random.Shared.NextDouble() * 0x100000000)));

        public uint InitialSeed { get; }

        public uint State { get; private set; }

        public LCG(long initialSeed)
        {
            InitialSeed = unchecked((uint)initialSeed);
            State = unchecked((uint)initialSeed);
        }

        public LCG() : this(DateTimeOffset.UtcNow.ToUnixTimeMilliseconds())
        {
        }

        public double Next()
        {
            State = unchecked(LcgMultiplier * State + LcgIncrement);
            return State / (double)0x100000000;
        }

        public int RangeInt(int min, int max)
        {
            State = unchecked(LcgMultiplier * State + LcgIncrement);
            return min + (int)(State / (double)0x100000000 * (max - min + 1));
        }

        public uint Seed(uint newSeed)
        {
            return State = newSeed;
        }

        public static double NextStatic()
        {
            _seed = unchecked(LcgMultiplier * _seed + LcgIncrement);
            return _seed / (double)0x100000000;
        }

        public static int RangeIntStatic(int min, int max)
        {
            return min + (int)(NextStatic() * (max - min + 1));
        }
    }
}
