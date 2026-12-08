class Solution {
    public long maxMatrixSum(int[][] matrix) {
        long total = 0;
        int negatives = 0;
        int smallest = Integer.MAX_VALUE;
        for (int[] row : matrix) {
            for (int x : row) {
                int size = Math.abs(x);
                total += size;
                if (x < 0) {
                    negatives++;
                }
                smallest = Math.min(smallest, size);
            }
        }
        // Each move flips two cells, so the count of negatives keeps its parity. An odd count leaves one
        // negative cell, and it is best to leave it on the smallest cell.
        if (negatives % 2 == 0) {
            return total;
        }
        return total - 2L * smallest;
    }
}
