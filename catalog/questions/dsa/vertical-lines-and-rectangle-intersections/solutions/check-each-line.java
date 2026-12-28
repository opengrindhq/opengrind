class Solution {
    public long countIntersections(int[] lines, int[][] rects) {
        long total = 0;
        for (int[] r : rects) {
            int x1 = r[0], x2 = r[2];
            for (int x : lines) {
                // A line on a side doesn't cross, so both comparisons are strict.
                if (x1 < x && x < x2) total += 2;
            }
        }
        return total;
    }
}
