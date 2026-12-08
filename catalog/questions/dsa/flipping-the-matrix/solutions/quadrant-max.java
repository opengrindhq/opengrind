class Solution {
    public int maxTopLeftSum(int[][] matrix) {
        int size = matrix.length;
        int half = size / 2;
        int total = 0;
        for (int i = 0; i < half; i++) {
            for (int j = 0; j < half; j++) {
                total += Math.max(
                        Math.max(matrix[i][j], matrix[i][size - 1 - j]),
                        Math.max(matrix[size - 1 - i][j], matrix[size - 1 - i][size - 1 - j]));
            }
        }
        return total;
    }
}
