class Solution {
    public long areaUnderCurve(int[] xs, int[] ys) {
        long total = 0;
        int i = 0;
        for (int x = xs[0]; x < xs[xs.length - 1]; x++) {
            // Step past every edge that ends at or before this strip.
            while (xs[i + 1] <= x) {
                i++;
            }
            int height = ys[i];
            total += height;
        }
        return total;
    }
}
