class Solution {
    public int[] coprimePrimeSums(int n) {
        int[] phi = new int[n + 1];
        for (int i = 0; i <= n; i++) phi[i] = i;
        List<Integer> primes = new ArrayList<>();
        for (int p = 2; p <= n; p++) {
            if (phi[p] == p) {
                primes.add(p);
                for (int m = p; m <= n; m += p) phi[m] -= phi[m] / p;
            }
        }
        int[] g = new int[n + 1];
        for (int p : primes) {
            for (int m = p; m <= n; m += p) g[m] += phi[m / p] + 1;
        }
        return Arrays.copyOfRange(g, 1, n + 1);
    }
}
