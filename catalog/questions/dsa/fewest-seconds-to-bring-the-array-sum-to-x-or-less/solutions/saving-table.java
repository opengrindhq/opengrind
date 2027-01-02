class Solution {
    public int minimumTime(int[] nums1, int[] nums2, int x) {
        int n = nums1.length;
        long totalStart = 0, totalStep = 0;
        long[][] items = new long[n][];  // {step, start}
        for (int i = 0; i < n; i++) {
            totalStart += nums1[i];
            totalStep += nums2[i];
            items[i] = new long[] {nums2[i], nums1[i]};
        }
        // Smallest step first, so bigger steps take later seconds.
        Arrays.sort(items, (p, q) -> Long.compare(p[0], q[0]));

        // saving[t]: the most that resets at seconds 1 to t can remove, using the values so far.
        long[] saving = new long[n + 1];
        for (int used = 1; used <= n; used++) {
            long step = items[used - 1][0], start = items[used - 1][1];
            for (int second = used; second >= 1; second--) {  // downward: one reset per value
                long skip = saving[second];
                long before = saving[second - 1];
                long reached = start + step * second;  // what it has grown to at that second
                long take = before + reached;
                saving[second] = Math.max(skip, take);
            }
        }

        // More seconds can make the total worse, so look at every one, earliest first.
        for (int seconds = 0; seconds <= n; seconds++) {
            long grown = totalStart + seconds * totalStep;
            long removed = saving[seconds];
            long lowest = grown - removed;
            if (lowest <= x) return seconds;
        }
        return -1;
    }
}
