class Solution {
    public boolean checkValid(int[][] matrix) {
        int n = matrix.length;
        for (int i = 0; i < n; i++) {
            boolean[] rowSeen = new boolean[n + 1];
            boolean[] colSeen = new boolean[n + 1];
            for (int j = 0; j < n; j++) {
                int rVal = matrix[i][j];
                int cVal = matrix[j][i];
                if (rowSeen[rVal] || colSeen[cVal]) {
                    return false;
                }
                rowSeen[rVal] = true;
                colSeen[cVal] = true;
            }
        }
        return true;
    }
}
