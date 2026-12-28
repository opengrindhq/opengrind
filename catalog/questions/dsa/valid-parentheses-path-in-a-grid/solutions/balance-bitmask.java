import java.math.BigInteger;
import java.util.Arrays;

class Solution {
    public boolean hasValidPath(char[][] grid) {
        int m = grid.length, n = grid[0].length;
        // reach[j]: bit b is 1 when some path can have balance b at column j.
        // Before the first cell nothing is open, so only balance 0 is possible.
        BigInteger[] reach = new BigInteger[n];
        Arrays.fill(reach, BigInteger.ZERO);
        reach[0] = BigInteger.ONE;
        for (int i = 0; i < m; i++) {
            for (int j = 0; j < n; j++) {
                // reach[j] still holds the cell above. Join in the cell to the left.
                if (j > 0) reach[j] = reach[j].or(reach[j - 1]);
                // An open bracket adds one to every balance: move the bits up one place.
                // A closing one moves them down, and bit 0 falls off: it would go below zero.
                if (grid[i][j] == '(') reach[j] = reach[j].shiftLeft(1);
                else reach[j] = reach[j].shiftRight(1);
            }
        }
        return reach[n - 1].testBit(0);
    }
}
