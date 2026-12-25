import java.util.ArrayList;
import java.util.List;

class Solution {
    public int maxEqualRowsAfterFlips(int[][] matrix) {
        int m = matrix.length;
        int n = matrix[0].length;
        int best = 0;
        // Try every set of columns to flip: bit j of mask means column j is flipped.
        for (long mask = 0; mask < (1L << n); mask++) {
            List<Integer> chosen = new ArrayList<>();
            for (int j = 0; j < n; j++) {
                if ((mask >> j & 1) == 1) chosen.add(j);
            }
            int[][] flipped = new int[m][];
            for (int i = 0; i < m; i++) {
                flipped[i] = matrix[i].clone();
                for (int j : chosen) flipped[i][j] ^= 1;
            }
            int constant = 0;
            for (int[] row : flipped) {
                boolean same = true;
                for (int cell : row) same = same && cell == row[0];
                if (same) constant++;
            }
            best = Math.max(best, constant);
        }
        return best;
    }
}
