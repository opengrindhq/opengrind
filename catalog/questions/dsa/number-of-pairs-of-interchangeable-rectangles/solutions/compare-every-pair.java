class Solution {
    public long interchangeableRectangles(int[][] rectangles) {
        int n = rectangles.length;
        long total = 0;
        for (int i = 0; i < n - 1; i++) {
            for (int j = i + 1; j < n; j++) {
                long w1 = rectangles[i][0], h1 = rectangles[i][1];
                long w2 = rectangles[j][0], h2 = rectangles[j][1];
                // w1 / h1 == w2 / h2, with both sides multiplied by h1 * h2.
                long p = w1 * h2;
                long q = w2 * h1;
                if (p == q) {
                    total += 1;
                }
            }
        }
        return total;
    }
}
