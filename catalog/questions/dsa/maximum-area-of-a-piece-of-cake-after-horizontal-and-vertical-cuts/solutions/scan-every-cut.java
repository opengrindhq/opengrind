class Solution {
    private static final long MOD = 1_000_000_007L;

    public int maxArea(int h, int w, int[] horizontalCuts, int[] verticalCuts) {
        long tallest = widestGap(h, horizontalCuts);
        long widest = widestGap(w, verticalCuts);
        long area = tallest * widest;
        return (int) (area % MOD);
    }

    private static int widestGap(int length, int[] cuts) {
        int[] points = new int[cuts.length + 2];
        System.arraycopy(cuts, 0, points, 1, cuts.length);
        points[points.length - 1] = length;
        int best = 0;
        for (int i = 1; i < points.length; i++) {
            int end = points[i];
            int start = 0;
            for (int point : points) {
                if (point < end) start = Math.max(start, point);
            }
            int gap = end - start;
            best = Math.max(best, gap);
        }
        return best;
    }
}
