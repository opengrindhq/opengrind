class Solution {
    public int xorAfterQueries(int[] nums, int[][] queries) {
        final long MOD = 1000000007L;
        int n = nums.length;
        long[] vals = new long[n];
        for (int i = 0; i < n; i++) {
            vals[i] = nums[i];
        }
        int block = (int) Math.sqrt(queries.length / 3.0) + 1;
        Map<Integer, List<int[]>> groups = new HashMap<>();
        for (int[] q : queries) {
            int l = q[0], r = q[1], k = q[2];
            long v = q[3];
            if (k >= block) {
                for (int idx = l; idx <= r; idx += k) {
                    vals[idx] = vals[idx] * v % MOD;
                }
            } else {
                groups.computeIfAbsent(k, key -> new ArrayList<>()).add(q);
            }
        }
        for (Map.Entry<Integer, List<int[]>> entry : groups.entrySet()) {
            int k = entry.getKey();
            long[] mult = new long[n];
            Arrays.fill(mult, 1L);
            for (int[] q : entry.getValue()) {
                int l = q[0], r = q[1];
                long v = q[3];
                mult[l] = mult[l] * v % MOD;
                int last = l + (r - l) / k * k; // the last index this query multiplies
                int after = last + k;
                if (after < n) {
                    long undo = modPow(v, MOD - 2, MOD); // v * undo is 1 modulo MOD
                    mult[after] = mult[after] * undo % MOD;
                }
            }
            for (int i = k; i < n; i++) {
                mult[i] = mult[i] * mult[i - k] % MOD;
            }
            for (int i = 0; i < n; i++) {
                vals[i] = vals[i] * mult[i] % MOD;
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
