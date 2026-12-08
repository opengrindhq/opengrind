class Solution {
    public int minSubmatrixSum(int[][] mat, long k) {
        final long MOD = 1000000007L;
        int n = mat.length, m = mat[0].length;
        List<long[]> cells = new ArrayList<>();
        long total = 0;
        for (int i = 0; i < n; i++) {
            long rowW = (long) (i + 1) * (n - i);
            for (int j = 0; j < m; j++) {
                long w = rowW * (j + 1) * (m - j);
                cells.add(new long[]{w, mat[i][j]});
                total = (total + (w % MOD) * mat[i][j]) % MOD;
            }
        }
        cells.sort((a, b) -> Long.compare(b[0], a[0]));
        long left = k;
        for (long[] c : cells) {
            if (left == 0) break;
            long d = Math.min(c[1], left);
            total = ((total - (d * c[0]) % MOD) % MOD + MOD) % MOD;
            left -= d;
        }
        return (int) total;
    }
}
