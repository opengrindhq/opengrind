class Solution {
    public int countFlips(int[][] matrix) {
        int n = matrix.length;
        boolean[] zeroRow = new boolean[n];
        boolean[] zeroCol = new boolean[n];
        for (int i = 0; i < n; i++)
            for (int j = 0; j < n; j++)
                if (matrix[i][j] == 0) { zeroRow[i] = true; zeroCol[j] = true; }
        int total = 0;
        for (int i = 0; i < n; i++)
            for (int j = 0; j < n; j++)
                if (matrix[i][j] == 1 && (zeroRow[i] || zeroCol[j])) total++;
        return total;
    }
}
