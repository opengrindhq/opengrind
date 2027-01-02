class Solution {
    public long[] emptyCellsAfterTasks(int n, int[] rows, int[] cols) {
        Set<Integer> markedRows = new HashSet<>();
        Set<Integer> markedCols = new HashSet<>();
        long[] out = new long[rows.length];
        for (int t = 0; t < rows.length; t++) {
            markedRows.add(rows[t]);
            markedCols.add(cols[t]);
            long freeRows = n - markedRows.size();
            long freeCols = n - markedCols.size();
            out[t] = freeRows * freeCols;
        }
        return out;
    }
}
