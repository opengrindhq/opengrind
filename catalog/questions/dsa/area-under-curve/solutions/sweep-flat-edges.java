class Solution {
    public long areaUnderCurve(int[] xs, int[] ys) {
        long total = 0;
        for (int i = 0; i + 1 < xs.length; i++) {
            long width = xs[i + 1] - xs[i];
            long area = width * ys[i];
            total += area;
        }
        return total;
    }
}
