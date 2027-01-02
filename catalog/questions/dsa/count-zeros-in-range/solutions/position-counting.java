class Solution {
    public long countZeros(long n) {
        long total = 0;
        for (long p = 1; p <= n; p *= 10) {
            long high = n / (p * 10);
            long cur = (n / p) % 10;
            long low = n % p;
            if (high > 0) {
                long full = (high - 1) * p;
                long last = (cur == 0) ? low + 1 : p;
                total += full + last;
            }
        }
        return total;
    }
}
