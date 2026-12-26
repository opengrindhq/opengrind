import java.util.*;

class Solution {
    public int[] sortMatrix(int[][] mat) {
        int n = mat.length;
        int[] values = new int[n * n];
        for (int r = 0; r < n; r++) {
            System.arraycopy(mat[r], 0, values, r * n, n);
        }
        Arrays.sort(values);
        return values;
    }
}
