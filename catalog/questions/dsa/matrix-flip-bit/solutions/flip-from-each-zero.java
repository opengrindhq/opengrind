import java.util.ArrayList;
import java.util.List;

class Solution {
    public int countFlips(int[][] matrix) {
        int n = matrix.length;
        // List every zero before flipping anything, so a flipped cell is never taken for one.
        List<int[]> zeros = new ArrayList<>();
        for (int r = 0; r < n; r++)
            for (int c = 0; c < n; c++)
                if (matrix[r][c] == 0) zeros.add(new int[] {r, c});
        int[][] after = new int[n][];  // flip in a copy and leave the input as it was
        for (int r = 0; r < n; r++) after[r] = matrix[r].clone();
        int total = 0;
        for (int[] zero : zeros) {
            int i = zero[0], j = zero[1];
            int fresh = 0;  // flips this zero adds
            for (int k = 0; k < n; k++) {
                // A 1 still left in the zero's row, then one in its column.
                if (after[i][k] == 1) { after[i][k] = 0; fresh++; }
                if (after[k][j] == 1) { after[k][j] = 0; fresh++; }
            }
            total += fresh;
        }
        return total;
    }
}
