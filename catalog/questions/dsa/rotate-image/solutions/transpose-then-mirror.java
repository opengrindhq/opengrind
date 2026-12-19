class Solution {
    public void rotate(int[][] matrix) {
        int size = matrix.length;
        for (int row = 0; row < size; row++) {
            for (int col = row + 1; col < size; col++) {
                int held = matrix[row][col];
                matrix[row][col] = matrix[col][row];
                matrix[col][row] = held;
            }
        }
        for (int row = 0; row < size; row++) {
            for (int left = 0, right = size - 1; left < right; left++, right--) {
                int held = matrix[row][left];
                matrix[row][left] = matrix[row][right];
                matrix[row][right] = held;
            }
        }
    }
}
