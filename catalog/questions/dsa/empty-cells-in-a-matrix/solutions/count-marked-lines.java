class Solution {
    public long[] emptyCellsAfterTasks(int n, int[] rows, int[] cols) {
        Set<Integer> markedRows = new HashSet<>();
        Set<Integer> markedCols = new HashSet<>();
        long[] out = new long[rows.length];
        for (int t = 0; t < rows.length; t++) {
            markedRows.add(rows[t]);
            markedCols.add(cols[t]);
            out[t] = (long) (n - markedRows.size()) * (n - markedCols.size());
        }
        return out;
    }
}
