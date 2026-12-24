import java.util.*;

class Solution {
    public int kthSmallest(int[][] matrix, int k) {
        int n = matrix.length;
        int[] values = new int[n * n];
        for (int r = 0; r < n; r++) {
            System.arraycopy(matrix[r], 0, values, r * n, n);
        }
        Arrays.sort(values);
        int position = k - 1;  // places are counted from 1, positions from 0
        return values[position];
    }
}
