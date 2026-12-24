class Solution {
    // Look along row i, then down column j, for a black pixel other than this one.
    private boolean isLonely(char[][] picture, int i, int j) {
        for (int c = 0; c < picture[0].length; c++)
            if (c != j && picture[i][c] == 'B') return false;
        for (int r = 0; r < picture.length; r++)
            if (r != i && picture[r][j] == 'B') return false;
        return true;
    }

    public int countLonelyPixels(char[][] picture) {
        int m = picture.length, n = picture[0].length;
        int total = 0;
        for (int i = 0; i < m; i++)
            for (int j = 0; j < n; j++)
                if (picture[i][j] == 'B' && isLonely(picture, i, j)) total++;
        return total;
    }
}
