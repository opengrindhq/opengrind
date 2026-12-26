class Solution {
    public boolean findRotation(int[][] mat, int[][] target) {
        int n = mat.length;
        int[][] current = mat;
        for (int turn = 0; turn < 4; turn++) {
            if (Arrays.deepEquals(current, target)) {
                return true;
            }
            int[][] turned = new int[n][n];
            for (int i = 0; i < n; i++) {
                for (int j = 0; j < n; j++) {
                    // Row i of the turned grid is column i of the old one, read from the bottom up.
                    int source = n - 1 - j;
                    turned[i][j] = current[source][i];
                }
            }
            current = turned;
        }
        return false;
    }
}
