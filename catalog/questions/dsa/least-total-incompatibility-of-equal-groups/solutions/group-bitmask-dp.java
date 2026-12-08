class Solution {
    public int minimumIncompatibility(int[] nums, int k) {
        int n = nums.length;
        int m = n / k;
        int full = (1 << n) - 1;
        final int INF = Integer.MAX_VALUE / 2;
        // groups[low]: every group of m positions with no repeated value, filed under its first position.
        List<int[]>[] groups = new List[n];
        for (int i = 0; i < n; i++) groups[i] = new ArrayList<>();
        for (int mask = 1; mask <= full; mask++) {
            if (Integer.bitCount(mask) != m) continue;
            int lo = Integer.MAX_VALUE, hi = Integer.MIN_VALUE;
            boolean repeat = false;
            for (int i = 0; i < n; i++) {
                if ((mask >> i & 1) == 0) continue;
                for (int j = 0; j < i; j++)
                    if ((mask >> j & 1) == 1 && nums[j] == nums[i]) repeat = true;
                lo = Math.min(lo, nums[i]);
                hi = Math.max(hi, nums[i]);
            }
            if (!repeat) groups[Integer.numberOfTrailingZeros(mask)].add(new int[] {mask, hi - lo});
        }
        int[] best = new int[full + 1];
        Arrays.fill(best, INF);
        best[0] = 0;
        for (int used = 0; used < full; used++) {
            if (best[used] >= INF) continue;
            int low = Integer.numberOfTrailingZeros(~used);
            for (int[] g : groups[low]) {
                if ((g[0] & used) != 0) continue;
                best[used | g[0]] = Math.min(best[used | g[0]], best[used] + g[1]);
            }
        }
        return best[full] >= INF ? -1 : best[full];
    }
}
