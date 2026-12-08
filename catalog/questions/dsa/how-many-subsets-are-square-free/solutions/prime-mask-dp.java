class Solution {
    public int squareFreeSubsets(int[] nums) {
        final long MOD = 1000000007L;
        int[] primes = {2, 3, 5, 7, 11, 13, 17, 19, 23, 29};
        long[] counts = new long[31];
        for (int v : nums) {
            counts[v]++;
        }
        int full = 1 << primes.length;
        long[] ways = new long[full];
        ways[0] = 1;
        for (int v = 2; v <= 30; v++) {
            if (counts[v] == 0) {
                continue;
            }
            int mask = 0;
            boolean squareFree = true;
            for (int i = 0; i < primes.length; i++) {
                int p = primes[i];
                if (v % (p * p) == 0) {
                    squareFree = false;
                    break;
                }
                if (v % p == 0) {
                    mask |= 1 << i;
                }
            }
            if (!squareFree) {
                continue;
            }
            for (int used = full - 1; used >= 0; used--) {
                if ((used & mask) == 0) {
                    ways[used | mask] = (ways[used | mask] + ways[used] * counts[v]) % MOD;
                }
            }
        }
        long total = 0;
        for (long w : ways) {
            total = (total + w) % MOD;
        }
        long power = 1;
        for (long i = 0; i < counts[1]; i++) {
            power = power * 2 % MOD;
        }
        return (int) ((total * power % MOD - 1 + MOD) % MOD);
    }
}
