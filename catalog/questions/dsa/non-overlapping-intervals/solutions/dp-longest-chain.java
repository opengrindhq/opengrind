class Solution {
    public int eraseOverlapIntervals(int[][] intervals) {
        int[][] ordered = intervals.clone();
        Arrays.sort(ordered, (a, b) -> Integer.compare(a[1], b[1]));
        int n = ordered.length;
        // best[i]: the most intervals that can stay when ordered[i] is the last of them.
        int[] best = new int[n];
        int longest = 0;
        for (int i = 0; i < n; i++) {
            int start = ordered[i][0];
            int before = 0;  // the longest chain that finishes by this start
            for (int j = 0; j < i; j++) {
                if (ordered[j][1] <= start) {
                    before = Math.max(before, best[j]);
                }
            }
            best[i] = before + 1;
            longest = Math.max(longest, best[i]);
        }
        int removed = n - longest;
        return removed;
    }
}
