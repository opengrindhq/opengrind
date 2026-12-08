class Solution {
    public int countSpecialPrimes(int n) {
        if (n < 2) return 0;
        boolean[] prime = new boolean[n + 1];
        Arrays.fill(prime, true);
        prime[0] = false;
        prime[1] = false;
        for (long i = 2; i * i <= n; i++) {
            if (prime[(int) i]) {
                for (long j = i * i; j <= n; j += i) prime[(int) j] = false;
            }
        }
        boolean[] rep = new boolean[n + 1];
        for (long a = 1; a * a + 1 <= n; a++) {
            for (long b = 1;; b++) {
                long v = a * a + b * b * b * b;
                if (v > n) break;
                rep[(int) v] = true;
            }
        }
        int count = 0;
        for (int p = 2; p <= n; p++) {
            if (prime[p] && rep[p]) count++;
        }
        return count;
    }
}
