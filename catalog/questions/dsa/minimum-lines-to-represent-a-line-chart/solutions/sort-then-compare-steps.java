import java.util.Arrays;

class Solution {
    public int minimumLines(int[][] stockPrices) {
        int[][] points = stockPrices.clone();
        Arrays.sort(points, (a, b) -> Integer.compare(a[0], b[0]));
        if (points.length <= 1) return 0;
        int lines = 1;
        for (int i = 2; i < points.length; i++) {
            long x0 = points[i - 2][0], y0 = points[i - 2][1];
            long x1 = points[i - 1][0], y1 = points[i - 1][1];
            long x2 = points[i][0], y2 = points[i][1];
            long riseBefore = y1 - y0, runBefore = x1 - x0;
            long riseNow = y2 - y1, runNow = x2 - x1;
            // Repeat each step until both cover the same days. They share a line only if they rise equally there.
            long heightBefore = riseBefore * runNow;
            long heightNow = riseNow * runBefore;
            if (heightBefore != heightNow) lines++;
        }
        return lines;
    }
}
