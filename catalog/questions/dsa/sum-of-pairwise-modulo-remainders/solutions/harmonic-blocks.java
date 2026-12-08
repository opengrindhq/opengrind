class Solution {
    public int pairwiseModSum(int n) {
        long MOD = 1000000007L;
        long total = 0;
        for (long i = 1; i <= n; i++) {
            long q = n / i, r = n % i;
            total = (total + i * (n - i) + (q - 1) * i * (i - 1) / 2 + r * (r + 1) / 2) % MOD;
        }
        return (int) ((2 * total) % MOD);
    }
}
