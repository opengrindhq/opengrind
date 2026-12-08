class Solution {
    public int minOperations(int[] nums) {
        int n = nums.length;
        int full = (1 << n) - 1;
        long[] total = new long[full + 1];
        for (int mask = 1; mask <= full; mask++) {
            int low = mask & -mask;
            long v = nums[Integer.numberOfTrailingZeros(low)];
            total[mask] = total[mask ^ low] + v * v;
        }
        boolean[] valid = new boolean[full + 1];
        for (int mask = 1; mask <= full; mask++) {
            long s = total[mask];
            valid[mask] = s > 0 && (s & (s - 1)) == 0;
        }
        final int INF = 1000000000;
        int[] best = new int[full + 1];
        Arrays.fill(best, INF);
        best[0] = 0;
        for (int mask = 1; mask <= full; mask++) {
            int low = mask & -mask;
            int rest = mask ^ low;
            int sub = rest;
            while (true) {
                int group = sub | low;
                if (valid[group] && best[mask ^ group] + 1 < best[mask]) {
                    best[mask] = best[mask ^ group] + 1;
                }
                if (sub == 0) break;
                sub = (sub - 1) & rest;
            }
        }
        return best[full] < INF ? best[full] : -1;
    }
}
