class Solution {
    public int minimumTime(int[] nums1, int[] nums2, int x) {
        int n = nums1.length;
        long totalStart = 0, totalStep = 0;
        long[][] items = new long[n][];
        for (int i = 0; i < n; i++) {
            totalStart += nums1[i];
            totalStep += nums2[i];
            items[i] = new long[] {nums2[i], nums1[i]};
        }
        Arrays.sort(items, (p, q) -> Long.compare(q[0], p[0]));

        if (enough(items, totalStart, totalStep, 0, x)) return 0;
        if (!enough(items, totalStart, totalStep, n, x)) return -1;
        int low = 0, high = n;
        while (high - low > 1) {
            int mid = (low + high) / 2;
            if (enough(items, totalStart, totalStep, mid, x)) high = mid;
            else low = mid;
        }
        return high;
    }

    private static boolean enough(long[][] items, long totalStart, long totalStep, int t, long x) {
        return totalStart + t * totalStep - bestSaving(items, t) <= x;
    }

    private static long bestSaving(long[][] items, int t) {
        final long NONE = Long.MIN_VALUE / 4;
        long[] saving = new long[t + 1];
        Arrays.fill(saving, NONE);
        saving[0] = 0;
        for (long[] item : items) {
            long step = item[0], start = item[1];
            for (int j = t; j >= 1; j--) {
                if (saving[j - 1] == NONE) continue;
                long gain = saving[j - 1] + start + step * (t - j + 1);
                if (gain > saving[j]) saving[j] = gain;
            }
        }
        long best = NONE;
        for (long value : saving) best = Math.max(best, value);
        return best;
    }
}
