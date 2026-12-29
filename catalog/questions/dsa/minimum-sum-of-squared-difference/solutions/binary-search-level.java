class Solution {
    public long minSumSquareDiff(int[] nums1, int[] nums2, int k1, int k2) {
        int n = nums1.length;
        long[] gaps = new long[n];
        long high = 0;
        for (int i = 0; i < n; i++) {
            gaps[i] = Math.abs(nums1[i] - nums2[i]);
            high = Math.max(high, gaps[i]);
        }
        long moves = (long) k1 + k2;
        long toZero = cost(gaps, 0);
        if (toZero <= moves) return 0;
        // Find the lowest level the steps can pay for. A higher level never costs more.
        long low = 1;
        while (low < high) {
            long mid = (low + high) / 2;
            long need = cost(gaps, mid);
            if (need <= moves) high = mid;
            else low = mid + 1;
        }
        long level = low;
        long spent = cost(gaps, level);
        long left = moves - spent;  // always fewer than the gaps at `level`
        long atLevel = 0;
        long below = 0;  // the squares of the gaps no step touches
        for (long gap : gaps) {
            if (gap >= level) {
                atLevel++;
            } else {
                long square = gap * gap;
                below += square;
            }
        }
        // Each step left over takes one more gap from `level` to one lower.
        long lower = level - 1;
        long stay = atLevel - left;
        long total = below + stay * level * level + left * lower * lower;
        return total;
    }

    // Steps needed to cut every gap down to `level`. A gap at or below it costs nothing.
    private long cost(long[] gaps, long level) {
        long total = 0;
        for (long gap : gaps) {
            if (gap > level) total += gap - level;
        }
        return total;
    }
}
