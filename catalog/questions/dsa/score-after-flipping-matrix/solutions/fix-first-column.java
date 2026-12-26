class Solution {
    public int matrixScore(int[][] grid) {
        int m = grid.length, n = grid[0].length;
        int[] flip = new int[m];
        for (int i = 0; i < m; i++) {
            // A row that starts with 0 is flipped, so the first column becomes all ones.
            flip[i] = grid[i][0] == 0 ? 1 : 0;
        }
        int total = 0;
        for (int j = 0; j < n; j++) {
            int asIs = 0;
            for (int i = 0; i < m; i++) asIs += grid[i][j] ^ flip[i];
            int ifFlipped = m - asIs;
            // Flipping the whole column turns its ones into zeros, so keep whichever side has more ones.
            int ones = Math.max(asIs, ifFlipped);
            int place = 1 << (n - 1 - j);
            int gain = ones * place;
            total += gain;
        }
        return total;
    }
}
