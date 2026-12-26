class Solution {
    public long sumOfLcm(int n) {
        long total = 0;
        for (long d = 1; d * d <= n; d++) {
            long remainder = n % d;
            if (remainder == 0) {
                // d divides n, and so does its partner n / d. Add the group sum of each.
                long other = n / d;
                long dSum = coprimeSum(d);
                total += dSum;
                if (d * d != n) {
                    long otherSum = coprimeSum(other);
                    total += otherSum;
                }
            }
        }
        return total * n;
    }

    // The group sum of m: the numbers from 1 to m that share no factor above 1 with m, added up.
    private long coprimeSum(long m) {
        if (m == 1) return 1;
        return m * totient(m) / 2;
    }

    // How many numbers from 1 to m share no factor above 1 with m.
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
