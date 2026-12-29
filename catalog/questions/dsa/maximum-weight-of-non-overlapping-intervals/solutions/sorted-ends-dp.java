class Solution {
    public long maxWeight(int[][] intervals) {
        int n = intervals.length;
        int[][] items = intervals.clone();
        Arrays.sort(items, (a, b) -> Integer.compare(a[1], b[1]));
        int[] ends = new int[n];
        for (int i = 0; i < n; i++) ends[i] = items[i][1];
        // before[i]: how many intervals end before item i starts. They are the first ones in the sorted order.
        int[] before = new int[n];
        for (int i = 0; i < n; i++) before[i] = countBelow(ends, items[i][0]);
        // best[j]: the most weight from the first j items, with the picks allowed so far.
        long[] best = new long[n + 1];
        for (int picks = 1; picks <= 4; picks++) {
            long[] cur = new long[n + 1];
            // take[i]: the most weight when item i is the last pick, so the others end before it starts.
            long[] take = new long[n];
            for (int i = 0; i < n; i++) take[i] = items[i][2] + best[before[i]];
            for (int i = 0; i < n; i++) cur[i + 1] = Math.max(cur[i], take[i]);
            best = cur;
        }
        return best[n];
    }

    // How many values in the sorted array are smaller than start.
    private static int countBelow(int[] ends, int start) {
        int lo = 0, hi = ends.length;
        while (lo < hi) {
            int mid = (lo + hi) >>> 1;
            if (ends[mid] < start) lo = mid + 1;
            else hi = mid;
        }
        return lo;
    }
}
