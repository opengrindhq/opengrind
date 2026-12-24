class Solution {
    public boolean isToeplitzMatrix(int[][] matrix) {
        // The top row and the left column have no cell before them on their diagonal, so start at 1.
        for (int i = 1; i < matrix.length; i++) {
            for (int j = 1; j < matrix[i].length; j++) {
                int before = matrix[i - 1][j - 1];
                int value = matrix[i][j];
                if (value != before) {
                    return false;
                }
            }
        }
        return true;
    }
}
