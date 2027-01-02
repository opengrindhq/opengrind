class Solution {
    public int[][] reconstructOccupancy(int[] columnCounts, int top, int bottom) {
        int n = columnCounts.length;
        int[] topRow = new int[n];
        int[] bottomRow = new int[n];
        for (int i = 0; i < n; i++) {
            if (columnCounts[i] == 2) {
                topRow[i] = 1;
                bottomRow[i] = 1;
                top--;
                bottom--;
            } else if (columnCounts[i] == 1) {
                // Every later column with two houses needs one house from the top row.
                int twosAhead = 0;
                for (int j = i + 1; j < n; j++) {
                    if (columnCounts[j] == 2) twosAhead++;
                }
                if (top > twosAhead) {
                    topRow[i] = 1;
                    top--;
                } else {
                    bottomRow[i] = 1;
                    bottom--;
                }
            }
        }
        if (top != 0 || bottom != 0) return new int[0][0];
        return new int[][] {topRow, bottomRow};
    }
}
