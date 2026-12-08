class Solution {
    public boolean findRotation(int[][] mat, int[][] target) {
        int n = mat.length;
        int[][] current = mat;
        for (int turn = 0; turn < 4; turn++) {
            if (Arrays.deepEquals(current, target)) {
                return true;
            }
            int[][] next = new int[n][n];
            for (int i = 0; i < n; i++) {
                for (int j = 0; j < n; j++) {
                    next[i][j] = current[n - 1 - j][i];
                }
            }
            current = next;
        }
        return false;
    }
}
