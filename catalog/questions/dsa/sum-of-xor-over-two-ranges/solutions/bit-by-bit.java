class Solution {
    private long ones(long n, int bit) {
        long period = 1L << (bit + 1);
        long half = 1L << bit;
        long full = (n + 1) / period;
        long rem = (n + 1) % period;
        return full * half + Math.max(0, rem - half);
    }

    public int xorSum(int a, int b, int c, int d) {
        final long MOD = 1000000007L;
        long lenA = b - a + 1;
        long lenC = d - c + 1;
        long total = 0;
        for (int bit = 0; bit < 13; bit++) {
            long aOnes = ones(b, bit) - ones(a - 1, bit);
            long cOnes = ones(d, bit) - ones(c - 1, bit);
            long differ = aOnes * (lenC - cOnes) + (lenA - aOnes) * cOnes;
            total += differ << bit;
        }
        return (int) (total % MOD);
    }
}
