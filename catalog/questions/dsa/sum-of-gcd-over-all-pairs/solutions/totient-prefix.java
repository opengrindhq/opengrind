class Solution {
    public int sumGcd(int n) {
        int[] phi = new int[n + 1];
        for (int i = 0; i <= n; i++) phi[i] = i;
        for (int p = 2; p <= n; p++) {
            if (phi[p] == p) {
                for (int k = p; k <= n; k += p) phi[k] -= phi[k] / p;
            }
        }
        long[] prefix = new long[n + 1];
        for (int m = 2; m <= n; m++) prefix[m] = prefix[m - 1] + phi[m];
        long total = 0;
        for (int d = 1; d <= n; d++) {
            int size = n / d;
            long pairs = prefix[size];
            long adds = d * pairs;
            total += adds;
        }
        return (int) total;
    }
}
