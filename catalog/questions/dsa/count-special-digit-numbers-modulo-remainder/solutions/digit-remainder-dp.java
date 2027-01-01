class Solution {
    public int countSpecialDigitNumbers(int d, int e, int f) {
        final long MOD = 1000000007L;
        // Sieve the primes up to position d.
        boolean[] isPrime = new boolean[d + 2];
        Arrays.fill(isPrime, true);
        isPrime[0] = false;
        isPrime[1] = false;
        for (int i = 2; i * i <= d + 1; i++)
            if (isPrime[i])
                for (int j = i * i; j <= d + 1; j += i)
                    isPrime[j] = false;
        // ways[r] counts the prefixes so far whose value leaves remainder r mod e.
        long[] ways = new long[e];
        ways[0] = 1;
        for (int k = 1; k <= d; k++) {
            int[] allowed;
            if (isPrime[k]) allowed = new int[]{2, 3, 5, 7};
            else if (k == 1) allowed = new int[]{1, 4, 6, 8, 9};
            else allowed = new int[]{0, 1, 4, 6, 8, 9};
            long[] before = ways;
            ways = new long[e];
            // Only a remainder some prefix leaves has anything to extend.
            List<Integer> reached = new ArrayList<>();
            for (int r = 0; r < e; r++)
                if (before[r] > 0) reached.add(r);
            for (int r : reached) {
                // The new remainder each digit leads to.
                int[] landed = new int[allowed.length];
                for (int i = 0; i < allowed.length; i++) landed[i] = (r * 10 + allowed[i]) % e;
                for (int nr : landed) ways[nr] = (ways[nr] + before[r]) % MOD;
            }
        }
        return (int) (ways[f] % MOD);
    }
}
