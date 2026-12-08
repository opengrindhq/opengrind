class Solution {
    public int countGoodSubsets(int[] nums) {
        final long mod = 1000000007L;
        int[] primes = {2, 3, 5, 7, 11, 13, 17, 19, 23, 29};
        int[] counts = new int[31];
        int ones = 0;
        for (int v : nums) {
            if (v == 1) ones++;
            else counts[v]++;
        }
        long[] ways = new long[1 << primes.length];
        ways[0] = 1;
        for (int v = 2; v <= 30; v++) {
            if (counts[v] == 0) continue;
            int m = 0, rest = v;
            boolean squareFree = true;
            for (int i = 0; i < primes.length; i++) {
                if (rest % primes[i] == 0) {
                    rest /= primes[i];
                    if (rest % primes[i] == 0) squareFree = false;
                    m |= 1 << i;
                }
            }
            if (!squareFree) continue;
            for (int mask = ways.length - 1; mask >= 0; mask--) {
                if ((mask & m) == 0 && ways[mask] != 0) {
                    ways[mask | m] = (ways[mask | m] + ways[mask] * counts[v]) % mod;
                }
            }
        }
        long total = 0;
        for (int mask = 1; mask < ways.length; mask++) total = (total + ways[mask]) % mod;
        long power = 1;
        for (int i = 0; i < ones; i++) power = power * 2 % mod;
        return (int) (total * power % mod);
    }
}
