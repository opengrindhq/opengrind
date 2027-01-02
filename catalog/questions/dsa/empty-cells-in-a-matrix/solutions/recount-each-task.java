class Solution {
    public long[] emptyCellsAfterTasks(int n, int[] rows, int[] cols) {
        boolean[] markedRows = new boolean[n];
        boolean[] markedCols = new boolean[n];
        long[] out = new long[rows.length];
        for (int t = 0; t < rows.length; t++) {
            markedRows[rows[t]] = true;
            markedCols[cols[t]] = true;
            int freeCols = 0;
            for (int j = 0; j < n; j++) {
                if (!markedCols[j]) freeCols++;
            }
            int[] emptyInRow = new int[n];
            long empty = 0;
            for (int i = 0; i < n; i++) {
                if (!markedRows[i]) emptyInRow[i] = freeCols;
                empty += emptyInRow[i];
            }
            out[t] = empty;
        }
        return out;
    }
}
