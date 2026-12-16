class Solution {
    public int eraseOverlapIntervals(int[][] intervals) {
        int[][] ordered = intervals.clone();
        Arrays.sort(ordered, (a, b) -> Integer.compare(a[1], b[1]));
        int kept = 0;
        int lastEnd = Integer.MIN_VALUE;  // nothing is kept yet, so nothing is in the way
        for (int[] iv : ordered) {
            int start = iv[0], end = iv[1];
            // Everything kept so far finishes by lastEnd, so one comparison is enough.
            if (start >= lastEnd) {
                kept++;
                lastEnd = end;
            }
        }
        int removed = ordered.length - kept;
        return removed;
    }
}
