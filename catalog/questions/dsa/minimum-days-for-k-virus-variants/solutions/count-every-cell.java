import java.util.ArrayList;
import java.util.List;

class Solution {
    public int minDays(int[][] points, int k) {
        // The best cell is never outside the smallest box that holds every start.
        int left = points[0][0], right = left, bottom = points[0][1], top = bottom;
        for (int[] p : points) {
            left = Math.min(left, p[0]);
            right = Math.max(right, p[0]);
            bottom = Math.min(bottom, p[1]);
            top = Math.max(top, p[1]);
        }
        int days = -1, best = 0;
        while (best < k) {
            days++;
            List<byte[]> held = new ArrayList<>(); // held[y - bottom][x - left] is how many variants cell (x, y) holds on this day
            for (int y = bottom; y <= top; y++) {
                byte[] row = new byte[right - left + 1];
                for (int x = left; x <= right; x++) {
                    int count = 0;
                    for (int[] p : points) {
                        if (Math.abs(x - p[0]) + Math.abs(y - p[1]) <= days) count++;
                    }
                    row[x - left] = (byte) count;
                    best = Math.max(best, count);
                }
                held.add(row);
            }
        }
        return days;
    }
}
