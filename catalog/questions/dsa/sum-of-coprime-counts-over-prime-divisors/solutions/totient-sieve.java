class Solution {
    public int[] coprimePrimeSums(int n) {
        int[] phi = new int[n + 1];
        for (int i = 0; i <= n; i++) phi[i] = i;
        List<Integer> primes = new ArrayList<>();
        for (int p = 2; p <= n; p++) {
            if (phi[p] == p) {
                primes.add(p);
                for (int m = p; m <= n; m += p) {
                    int share = phi[m] / p;
                    phi[m] -= share;
                }
            }
        }
        int[] s = new int[n + 1];
        for (int q : primes) {
            for (int m = q; m <= n; m += q) {
                int x = m / q;
                int c = phi[x] + 1;
                s[m] += c;
            }
        }
        return Arrays.copyOfRange(s, 1, n + 1);
    }
}
