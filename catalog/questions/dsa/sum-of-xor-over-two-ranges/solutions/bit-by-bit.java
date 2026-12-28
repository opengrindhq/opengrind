class Solution {
    // How many numbers in 0..n have a 1 in this place. The digit repeats in groups: place zeros, then place ones.
    // Each whole group holds place ones. In the numbers left over, the first place of them are zeros.
    private long ones(long n, long place) {
        return (n + 1) / (2 * place) * place + Math.max(0, (n + 1) % (2 * place) - place);
    }

    public int xorSum(int a, int b, int c, int d) {
        final long MOD = 1000000007L;
        long lenA = b - a + 1;
        long lenC = d - c + 1;
        long total = 0;
        // 5000 < 8192 = 2^13, so bits 0 to 12 are enough.
        for (int bit = 0; bit < 13; bit++) {
            long place = 1L << bit;
            long aOnes = ones(b, place) - ones(a - 1, place);
            long aZeros = lenA - aOnes;
            long cOnes = ones(d, place) - ones(c - 1, place);
            long cZeros = lenC - cOnes;
            // A pair differs here when one number has a 1 and the other has a 0.
            long differ = aOnes * cZeros + aZeros * cOnes;
            long added = differ * place;
            total += added;
        }
        return (int) (total % MOD);
    }
}
