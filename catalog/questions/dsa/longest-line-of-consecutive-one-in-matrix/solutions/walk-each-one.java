class Solution {
    public int longestLine(int[][] mat) {
        int m = mat.length, n = mat[0].length;
        int[][] directions = {{0, 1}, {1, 0}, {1, 1}, {1, -1}};  // across, down, down-right, down-left
        int[] lengths = new int[4];  // one length for each direction, from the cell in hand
        int best = 0;
        for (int i = 0; i < m; i++)
            for (int j = 0; j < n; j++) {
                if (mat[i][j] != 1) continue;
                for (int d = 0; d < 4; d++) {
                    int length = 0;
                    int r = i, c = j;
                    while (0 <= r && r < m && 0 <= c && c < n && mat[r][c] == 1) {
                        length++;
                        r += directions[d][0];
                        c += directions[d][1];
                    }
                    lengths[d] = length;
                    best = Math.max(best, lengths[d]);
                }
            }
        return best;
    }
}
