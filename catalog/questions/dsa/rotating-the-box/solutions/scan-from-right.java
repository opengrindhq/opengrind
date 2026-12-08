import java.util.Arrays;

class Solution {
    public char[][] rotateTheBox(char[][] boxGrid) {
        int m = boxGrid.length, n = boxGrid[0].length;
        char[][] result = new char[n][m];
        for (char[] row : result) {
            Arrays.fill(row, '.');
        }
        for (int r = 0; r < m; r++) {
            // The lowest spot the next stone in this row can reach.
            int freeSpot = n - 1;
            for (int c = n - 1; c >= 0; c--) {
                char cell = boxGrid[r][c];
                if (cell == '*') {
                    result[c][m - 1 - r] = '*';
                    freeSpot = c - 1;
                } else if (cell == '#') {
                    result[freeSpot][m - 1 - r] = '#';
                    freeSpot--;
                }
            }
        }
        return result;
    }
}
