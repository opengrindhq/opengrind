class Solution {
    public int countLonelyPixels(char[][] picture) {
        int m = picture.length, n = picture[0].length;
        int[] rowCount = new int[m];
        int[] colCount = new int[n];
        // First pass: each black pixel adds one to its row and one to its column.
        for (int i = 0; i < m; i++)
            for (int j = 0; j < n; j++)
                if (picture[i][j] == 'B') {
                    rowCount[i]++;
                    colCount[j]++;
                }
        // Second pass: a black pixel is lonely when both counts are only itself.
        int total = 0;
        for (int i = 0; i < m; i++)
            for (int j = 0; j < n; j++)
                if (picture[i][j] == 'B') {
                    int inRow = rowCount[i], inCol = colCount[j];
                    if (inRow == 1 && inCol == 1) total++;
                }
        return total;
    }
}
