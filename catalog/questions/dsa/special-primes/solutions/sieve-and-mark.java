class Solution {
    public int countSpecialPrimes(int n) {
        if (n < 2) return 0;

        // Strike out every number that a smaller prime divides.
        boolean[] prime = new boolean[n + 1];
        Arrays.fill(prime, true);
        prime[0] = false;
        prime[1] = false;
        for (long i = 2; i * i <= n; i++) {
            if (prime[(int) i]) {
                long start = i * i;
                for (long j = start; j <= n; j += i) prime[(int) j] = false;
            }
        }

        // Mark every sum of a square and a fourth power that fits.
        boolean[] marked = new boolean[n + 1];
        for (long a = 1; a * a + 1 <= n; a++) {
            long square = a * a;
            for (long b = 1;; b++) {
                long fourth = b * b * b * b;
                long v = square + fourth;
                if (v > n) break;
                marked[(int) v] = true;
            }
        }

        // Count the numbers that are in both lists.
        int count = 0;
        for (int p = 2; p <= n; p++) {
            if (prime[p] && marked[p]) count++;
        }
        return count;
    }
}
