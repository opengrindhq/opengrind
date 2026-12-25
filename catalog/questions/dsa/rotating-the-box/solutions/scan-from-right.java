import java.util.Arrays;

class Solution {
    public char[][] rotateTheBox(char[][] boxGrid) {
        int m = boxGrid.length, n = boxGrid[0].length;
        char[][] result = new char[n][m];
        for (char[] row : result) {
            Arrays.fill(row, '.');
        }
        for (int r = 0; r < m; r++) {
            // Row r of the crate becomes this column of the result.
            int column = m - 1 - r;
            // The lowest spot the next stone in this row can reach, counting from the floor end.
            int freeSpot = n - 1;
            for (int c = n - 1; c >= 0; c--) {
                char cell = boxGrid[r][c];
                if (cell == '*') {
                    result[c][column] = '*';
                    freeSpot = c - 1;
                } else if (cell == '#') {
                    result[freeSpot][column] = '#';
                    freeSpot--;
                }
            }
        }
        return result;
    }
}
