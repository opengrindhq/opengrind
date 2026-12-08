class Solution {
    public long sumOfLcm(int n) {
        long total = 0;
        for (long d = 1; d * d <= n; d++) {
            if (n % d == 0) {
                total += coprimeSum(d);
                if (d * d != n) total += coprimeSum(n / d);
            }
        }
        return total * n;
    }

    private long coprimeSum(long m) {
        if (m == 1) return 1;
        return m * totient(m) / 2;
    }

    private long totient(long m) {
        long result = m;
        for (long p = 2; p * p <= m; p++) {
            if (m % p == 0) {
                while (m % p == 0) m /= p;
                result -= result / p;
            }
        }
        if (m > 1) result -= result / m;
        return result;
    }
}
