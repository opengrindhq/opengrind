class Solution {
    public long areaUnderCurve(int[] xs, int[] ys) {
        long total = 0;
        for (int i = 0; i + 1 < xs.length; i++) {
            total += (long) (xs[i + 1] - xs[i]) * ys[i];
        }
        return total;
    }
}
