class Solution {
    private final int[][] rects;
    private final long[] totals;  // covered points up to and including each rectangle
    private final Random rng = new Random();

    public Solution(int[][] rects) {
        this.rects = rects;
        this.totals = new long[rects.length];
        long total = 0;
        for (int i = 0; i < rects.length; i++) {
            total += (long) (rects[i][2] - rects[i][0] + 1) * (rects[i][3] - rects[i][1] + 1);
            totals[i] = total;
        }
    }

    public int[] pick() {
        long r = Math.floorMod(rng.nextLong(), totals[totals.length - 1]);
        // The first rectangle whose running total is above r holds the point.
        int lo = 0, hi = totals.length - 1;
        while (lo < hi) {
            int mid = (lo + hi) / 2;
            if (totals[mid] > r) hi = mid;
            else lo = mid + 1;
        }
        int[] rect = rects[lo];
        long offset = r - (lo > 0 ? totals[lo - 1] : 0);
        long width = rect[2] - rect[0] + 1;
        int across = (int) (offset % width);
        int up = (int) (offset / width);
        return new int[] {rect[0] + across, rect[1] + up};
    }
}
