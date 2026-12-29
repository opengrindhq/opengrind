class Solution {
    public int commonElement(int[][] matrix) {
        for (int c = 0; c < matrix[0].length; c++) {
            int value = matrix[0][c];
            boolean inEvery = true;
            for (int r = 1; r < matrix.length; r++) {
                boolean found = contains(matrix[r], value);
                if (!found) {
                    inEvery = false;
                    break;
                }
            }
            if (inEvery) return value;
        }
        return -1;
    }

    private boolean contains(int[] row, int value) {
        for (int other : row) {
            if (other == value) return true;
        }
        return false;
    }
}
