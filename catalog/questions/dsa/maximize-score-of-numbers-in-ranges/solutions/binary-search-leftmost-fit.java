class Solution {
    public int maxPossibleScore(int[] start, int d) {
        int n = start.length;
        long[] points = new long[n];
        for (int i = 0; i < n; i++) points[i] = start[i];
        Arrays.sort(points);
        long low = 0, high = (points[n - 1] + d - points[0]) / (n - 1);
        while (low < high) {
            long gap = (low + high + 1) / 2;  // round up, so moving low onto gap always shrinks the range
            long[] picks = new long[n];
            picks[0] = points[0];
            int placed = 1;
            for (int i = 1; i < n; i++) {
                long last = picks[i - 1];
                long least = last + gap;  // anything lower is too close to the last pick
                long end = points[i] + d;
                long pick = Math.max(points[i], least);
                if (pick > end) break;
                picks[placed++] = pick;
            }
            if (placed == n) low = gap;  // the same picks suit every narrower gap; this one may still be the widest
            else high = gap - 1;  // too wide, so every wider gap is too
        }
        return (int) low;
    }
}
