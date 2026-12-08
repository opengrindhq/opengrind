class Solution {
    public boolean isIdempotent(int[][] matrix) {
        int n = matrix.length;
        for (int i = 0; i < n; i++) {
            int[] row = new int[n];
            for (int k = 0; k < n; k++) {
                int a = matrix[i][k];
                if (a != 0) {
                    for (int j = 0; j < n; j++) row[j] += a * matrix[k][j];
                }
            }
            if (!Arrays.equals(row, matrix[i])) return false;
        }
        return true;
    }
}
