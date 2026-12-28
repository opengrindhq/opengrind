class Solution {
    public int minNonZeroProduct(int p) {
        final long MOD = 1_000_000_007L;
        long largest = (1L << p) - 1;
        // The largest value stays. Each of the 2^(p-1) - 1 pairs of opposite values becomes 1 and largest - 1.
        long pairs = (1L << (p - 1)) - 1;
        long base = (largest - 1) % MOD, result = 1, left = pairs;
        while (left > 0) {
            if (left % 2 == 1) result = result * base % MOD;
            base = base * base % MOD;
            left /= 2;
        }
        long answer = largest % MOD * result % MOD;
        return (int) answer;
    }
}
