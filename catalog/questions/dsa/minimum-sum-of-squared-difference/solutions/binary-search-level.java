class Solution {
    public long minSumSquareDiff(int[] nums1, int[] nums2, int k1, int k2) {
        int n = nums1.length;
        long[] diffs = new long[n];
        long high = 0;
        for (int i = 0; i < n; i++) {
            diffs[i] = Math.abs(nums1[i] - nums2[i]);
            high = Math.max(high, diffs[i]);
        }
        long moves = (long) k1 + k2;
        if (cost(diffs, 0) <= moves) return 0;
        long low = 1;
        while (low < high) {
            long mid = (low + high) / 2;
            if (cost(diffs, mid) <= moves) high = mid;
            else low = mid + 1;
        }
        long level = low;
        long left = moves - cost(diffs, level);
        long atLevel = 0, result = 0;
        for (long d : diffs) {
            if (d >= level) atLevel++;
            else result += d * d;
        }
        return result + (atLevel - left) * level * level + left * (level - 1) * (level - 1);
    }

    // Moves needed to bring every gap down to `level`.
    private long cost(long[] diffs, long level) {
        long total = 0;
        for (long d : diffs) {
            if (d > level) total += d - level;
        }
        return total;
    }
}
