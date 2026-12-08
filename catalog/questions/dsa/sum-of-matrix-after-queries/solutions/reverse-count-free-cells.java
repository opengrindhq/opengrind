class Solution {
    public long matrixSumQueries(int n, int[][] queries) {
        boolean[] rowFixed = new boolean[n];
        boolean[] colFixed = new boolean[n];
        int rowsFixed = 0, colsFixed = 0;
        long total = 0;
        for (int q = queries.length - 1; q >= 0; q--) {
            int kind = queries[q][0], index = queries[q][1], value = queries[q][2];
            if (kind == 0) {
                if (!rowFixed[index]) {
                    rowFixed[index] = true;
                    rowsFixed++;
                    total += (long) value * (n - colsFixed);
                }
            } else if (!colFixed[index]) {
                colFixed[index] = true;
                colsFixed++;
                total += (long) value * (n - rowsFixed);
            }
        }
        return total;
    }
}
