class Solution {
    private static final long MOD = 1_000_000_007L;

    public int maxArea(int h, int w, int[] horizontalCuts, int[] verticalCuts) {
        long product = widestGap(h, horizontalCuts) * widestGap(w, verticalCuts);
        return (int) (product % MOD);
    }

    private static long widestGap(int length, int[] cuts) {
        int[] points = cuts.clone();
        Arrays.sort(points);
        long best = 0;
        long previous = 0;
        for (int cut : points) {
            best = Math.max(best, cut - previous);
            previous = cut;
        }
        return Math.max(best, length - previous);
    }
}
