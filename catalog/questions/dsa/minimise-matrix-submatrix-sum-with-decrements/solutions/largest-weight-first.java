class Solution {
    private List<long[]> countBlocks(int[][] mat) {
        int n = mat.length, m = mat[0].length;
        List<long[]> cells = new ArrayList<>();
        for (int i = 0; i < n; i++) {
            for (int j = 0; j < m; j++) {
                long starts = (long) (i + 1) * (j + 1);  // cells that can be a block's top-left corner
                long ends = (long) (n - i) * (m - j);    // cells that can be its bottom-right corner
                long blocks = starts * ends;             // blocks that hold this cell
                cells.add(new long[]{blocks, mat[i][j]});
            }
        }
        return cells;
    }

    public int minSubmatrixSum(int[][] mat, long k) {
        final long MOD = 1000000007L;
        List<long[]> cells = countBlocks(mat);
        long total = 0;
        for (long[] c : cells) {
            long w = c[0], v = c[1];
            long share = (w % MOD) * v;
            total = (total + share) % MOD;
        }
        cells.sort((a, b) -> Long.compare(b[0], a[0]));
        long left = k;
        for (long[] c : cells) {
            if (left == 0) break;
            long w = c[0], v = c[1];
            long d = Math.min(v, left);
            left -= d;
            long saved = d * w;
            total = ((total - saved % MOD) % MOD + MOD) % MOD;
        }
        return (int) total;
    }
}
