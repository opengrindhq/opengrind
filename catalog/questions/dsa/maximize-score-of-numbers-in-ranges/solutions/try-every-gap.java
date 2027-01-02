class Solution {
    public int maxPossibleScore(int[] start, int d) {
        int n = start.length;
        long[] points = new long[n];
        for (int i = 0; i < n; i++) points[i] = start[i];
        Arrays.sort(points);
        long widest = (points[n - 1] + d - points[0]) / (n - 1);  // an even share of the whole span
        long best = 0;
        for (long gap = 0; gap <= widest; gap++) {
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
            if (placed == n) best = gap;  // wider than every gap that fit before it
        }
        return (int) best;
    }
}
