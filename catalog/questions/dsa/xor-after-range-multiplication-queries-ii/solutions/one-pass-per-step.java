class Solution {
    public int xorAfterQueries(int[] nums, int[][] queries) {
        final long MOD = 1000000007L;
        int n = nums.length;
        long[] vals = new long[n];
        for (int i = 0; i < n; i++) {
            vals[i] = nums[i];
        }
        Map<Integer, List<int[]>> groups = new HashMap<>();
        for (int[] q : queries) {
            groups.computeIfAbsent(q[2], key -> new ArrayList<>()).add(q);
        }
        for (Map.Entry<Integer, List<int[]>> entry : groups.entrySet()) {
            int k = entry.getKey();
            // change[i] is what the factor is multiplied by when a chain reaches index i.
            long[] change = new long[n];
            Arrays.fill(change, 1L);
            for (int[] q : entry.getValue()) {
                int l = q[0], r = q[1];
                long v = q[3];
                int last = l + (r - l) / k * k; // the last index this query multiplies
                int after = last + k;
                long undo = modPow(v, MOD - 2, MOD); // v * undo is 1 modulo MOD
                change[l] = change[l] * v % MOD;
                if (after < n) {
                    change[after] = change[after] * undo % MOD;
                }
            }
            long[] factor = new long[n];
            for (int i = 0; i < n; i++) {
                int back = i - k;
                long carried = back >= 0 ? factor[back] : 1L;
                factor[i] = carried * change[i] % MOD;
                vals[i] = vals[i] * factor[i] % MOD;
            }
        }
        long result = 0;
        for (long x : vals) {
            result ^= x;
        }
        return (int) result;
    }

    private long modPow(long base, long exp, long mod) {
        long result = 1;
        base %= mod;
        while (exp > 0) {
            if ((exp & 1) == 1) {
                result = result * base % mod;
            }
            base = base * base % mod;
            exp >>= 1;
        }
        return result;
    }
}
