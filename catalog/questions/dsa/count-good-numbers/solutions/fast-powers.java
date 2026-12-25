class Solution {
    public int countGoodNumbers(long n) {
        long mod = 1_000_000_007L;
        // Even positions are 0, 2, 4, ...; there are (n + 1) / 2 of them. The rest are odd.
        long evenPositions = (n + 1) / 2;
        long oddPositions = n / 2;
        long evenWays = power(5, evenPositions, mod);
        long oddWays = power(4, oddPositions, mod);
        long total = evenWays * oddWays % mod;
        return (int) total;
    }

    private long power(long base, long exp, long mod) {
        long result = 1;
        long left = exp;
        while (left > 0) {
            if (left % 2 == 1) {
                result = result * base % mod;
            }
            base = base * base % mod;
            left /= 2;
        }
        return result;
    }
}
