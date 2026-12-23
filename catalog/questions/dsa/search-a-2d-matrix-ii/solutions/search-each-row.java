class Solution {
    public boolean searchMatrix(int[][] matrix, int target) {
        for (int[] row : matrix) {
            int lo = 0, hi = row.length - 1;
            while (lo <= hi) {
                int mid = lo + (hi - lo) / 2;
                int value = row[mid];
                if (value == target) return true;
                if (value < target) lo = mid + 1;
                else hi = mid - 1;
            }
        }
        return false;
    }
}
