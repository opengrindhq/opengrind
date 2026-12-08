class Solution {
    public int matrixMedian(int[][] matrix) {
        int rows = matrix.length, cols = matrix[0].length;
        long need = ((long) rows * cols + 1) / 2;
        int low = matrix[0][0], high = matrix[0][cols - 1];
        for (int[] row : matrix) {
            low = Math.min(low, row[0]);
            high = Math.max(high, row[cols - 1]);
        }
        while (low < high) {
            int mid = low + (high - low) / 2;
            long count = 0;
            for (int[] row : matrix) count += countAtMost(row, mid);
            if (count >= need) high = mid;
            else low = mid + 1;
        }
        return low;
    }

    private int countAtMost(int[] row, int x) {
        int lo = 0, hi = row.length;
        while (lo < hi) {
            int m = (lo + hi) / 2;
            if (row[m] <= x) lo = m + 1;
            else hi = m;
        }
        return lo;
    }
}
