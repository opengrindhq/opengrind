class Solution {
    public int countNegatives(int[][] grid) {
        int cols = grid[0].length;
        int total = 0;
        for (int[] row : grid) {
            int lo = 0, hi = cols;  // the row's negatives start somewhere from lo to hi
            while (lo < hi) {
                int mid = (lo + hi) / 2;
                int value = row[mid];
                if (value < 0) {
                    hi = mid;
                } else {
                    lo = mid + 1;
                }
            }
            int count = cols - lo;
            total += count;
        }
        return total;
    }
}
