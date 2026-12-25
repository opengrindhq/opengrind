import java.util.Arrays;

class Solution {
    public int maxEqualRowsAfterFlips(int[][] matrix) {
        int n = matrix[0].length;
        int best = 0;
        int[] flips_a = new int[n];
        int[] flips_b = new int[n];
        for (int[] a : matrix) {
            // The columns to flip so that every cell of a equals its first cell.
            for (int j = 0; j < n; j++) flips_a[j] = a[j] ^ a[0];
            int count = 0;
            for (int[] b : matrix) {
                for (int j = 0; j < n; j++) flips_b[j] = b[j] ^ b[0];
                if (Arrays.equals(flips_a, flips_b)) count++;
            }
            best = Math.max(best, count);
        }
        return best;
    }
}
