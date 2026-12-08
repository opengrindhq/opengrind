class Solution {
    public boolean hasValidPath(char[][] grid) {
        int m = grid.length, n = grid[0].length;
        // reach[j]: bit b is set when some path can reach the cell in column j with balance b.
        java.math.BigInteger[] reach = new java.math.BigInteger[n];
        java.util.Arrays.fill(reach, java.math.BigInteger.ZERO);
        for (int i = 0; i < m; i++) {
            for (int j = 0; j < n; j++) {
                java.math.BigInteger incoming = (i == 0 && j == 0) ? java.math.BigInteger.ONE : java.math.BigInteger.ZERO;
                if (i > 0) incoming = incoming.or(reach[j]);
                if (j > 0) incoming = incoming.or(reach[j - 1]);
                reach[j] = grid[i][j] == '(' ? incoming.shiftLeft(1) : incoming.shiftRight(1);
            }
        }
        return reach[n - 1].testBit(0);
    }
}
