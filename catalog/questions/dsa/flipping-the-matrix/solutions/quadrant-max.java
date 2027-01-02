class Solution {
    public int maxTopLeftSum(int[][] matrix) {
        int size = matrix.length;
        int half = size / 2;
        int total = 0;
        for (int i = 0; i < half; i++) {
            for (int j = 0; j < half; j++) {
                int farRow = size - 1 - i;
                int farCol = size - 1 - j;
                int best = Math.max(
                        Math.max(matrix[i][j], matrix[i][farCol]),
                        Math.max(matrix[farRow][j], matrix[farRow][farCol]));
                total += best;
            }
        }
        return total;
    }
}
