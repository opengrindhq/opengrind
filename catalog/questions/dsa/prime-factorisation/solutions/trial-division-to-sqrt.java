class Solution {
    public long[] primeFactors(long n) {
        long[] out = new long[12];
        int k = 0;
        for (long d = 2; d * d <= n; d++) {
            if (n % d == 0) {
                out[k++] = d;
                while (n % d == 0) n /= d;
            }
        }
        if (n > 1) out[k++] = n;
        return Arrays.copyOf(out, k);
    }
}
