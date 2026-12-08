class Solution {
    public int maxValue(int[][] events, int k) {
        int[][] ordered = Arrays.copyOf(events, events.length);
        Arrays.sort(ordered, (a, b) -> Integer.compare(a[1], b[1]));
        int n = ordered.length;
        int[] ends = new int[n];
        for (int i = 0; i < n; i++) {
            ends[i] = ordered[i][1];
        }
        // The events that end before this one starts are exactly the first ones in the sorted order.
        int[] before = new int[n];
        for (int i = 0; i < n; i++) {
            int lo = 0, hi = n;
            while (lo < hi) {
                int mid = (lo + hi) / 2;
                if (ends[mid] < ordered[i][0]) {
                    lo = mid + 1;
                } else {
                    hi = mid;
                }
            }
            before[i] = lo;
        }
        long[] prev = new long[n + 1];
        for (int c = 0; c < k; c++) {
            long[] cur = new long[n + 1];
            for (int i = 0; i < n; i++) {
                cur[i + 1] = Math.max(cur[i], (long) ordered[i][2] + prev[before[i]]);
            }
            prev = cur;
        }
        return (int) prev[n];
    }
}
