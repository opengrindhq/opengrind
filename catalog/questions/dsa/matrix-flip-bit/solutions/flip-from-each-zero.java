class Solution {
    private int flipFrom(int[][] after, int i, int j) {
        int n = after.length;
        int fresh = 0;
        for (int k = 0; k < n; k++) {
            // A 1 in the zero's row that is not flipped yet.
            if (after[i][k] == 1) { after[i][k] = 0; fresh++; }
            // A 1 in the zero's column that is not flipped yet.
            if (after[k][j] == 1) { after[k][j] = 0; fresh++; }
        }
        return fresh;
    }

    public int countFlips(int[][] matrix) {
        int n = matrix.length;
        int[][] after = new int[n][];  // flip on a copy, so the original zeros stay readable
        for (int i = 0; i < n; i++) after[i] = matrix[i].clone();
        int total = 0;
        for (int i = 0; i < n; i++)
            for (int j = 0; j < n; j++)
                if (matrix[i][j] == 0) total += flipFrom(after, i, j);
        return total;
    }
}
