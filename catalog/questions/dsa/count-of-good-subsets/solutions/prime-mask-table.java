class Solution {
    private static final int MOD = 1000000007;
    private static final int[] PRIMES = {2, 3, 5, 7, 11, 13, 17, 19, 23, 29};

    // The primes of v, one bit for each. 0 when a prime divides v twice.
    private int primeMask(int v) {
        int mask = 0;
        for (int i = 0; i < PRIMES.length; i++) {
            if (v % PRIMES[i] == 0) {
                v /= PRIMES[i];
                if (v % PRIMES[i] == 0) return 0;
                mask |= 1 << i;
            }
        }
        return mask;
    }

    public int countGoodSubsets(int[] nums) {
        int[] counts = new int[31];
        for (int v : nums) counts[v]++;
        int ones = counts[1];

        // ways[used]: how many subsets so far use exactly the primes in used.
        long[] ways = new long[1 << PRIMES.length];
        ways[0] = 1;
        for (int v = 2; v <= 30; v++) {
            int copies = counts[v];
            if (copies == 0) continue;
            int m = primeMask(v);
            boolean squareFree = m > 0;
            if (!squareFree) continue;
            for (int used = 0; used < ways.length; used++) {
                long count = ways[used];
                if ((used & m) != 0 || count == 0) continue;
                int joined = used | m;
                long added = count * copies;
                ways[joined] = (ways[joined] + added) % MOD;
            }
        }

        long total = 0;
        for (int used = 1; used < ways.length; used++) total = (total + ways[used]) % MOD;
        long answer = total;
        for (int i = 0; i < ones; i++) answer = answer * 2 % MOD;
        return (int) answer;
    }
}
