import java.util.Arrays;

class Solution {
    public int matrixMedian(int[][] matrix) {
        int cols = matrix[0].length;
        int[] cells = new int[matrix.length * cols];
        int filled = 0;
        for (int[] row : matrix) {
            System.arraycopy(row, 0, cells, filled, cols);
            filled += cols;
        }
        int[] values = cells.clone();
        Arrays.sort(values);
        int middle = values.length / 2; // positions count from 0, and the number of cells is odd
        return values[middle];
    }
}
