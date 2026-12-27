import java.util.Arrays;
import java.util.stream.LongStream;

class Solution {
    public int maxProductPath(int[][] grid) {
        final long MOD = 1_000_000_007L;
        int m = grid.length, n = grid[0].length;
        // best and worst: the largest and the smallest product of any path that reaches each cell.
        long[][] best = new long[m][n];
        long[][] worst = new long[m][n];
        for (int r = 0; r < m; r++) {
            for (int c = 0; c < n; c++) {
                long v = grid[r][c];
                if (r == 0 && c == 0) {
                    best[r][c] = v;
                    worst[r][c] = v;
                    continue;
                }
                // A negative number swaps the order, so the largest product can come from the smallest one before it.
                long[] above = r > 0 ? new long[] {best[r - 1][c], worst[r - 1][c]} : new long[0];
                long[] left = c > 0 ? new long[] {best[r][c - 1], worst[r][c - 1]} : new long[0];
                long[] fromAbove = Arrays.stream(above).map(x -> x * v).toArray();
                long[] fromLeft = Arrays.stream(left).map(x -> x * v).toArray();
                best[r][c] = LongStream.concat(Arrays.stream(fromAbove), Arrays.stream(fromLeft)).max().getAsLong();
                worst[r][c] = LongStream.concat(Arrays.stream(fromAbove), Arrays.stream(fromLeft)).min().getAsLong();
            }
        }
        long result = best[m - 1][n - 1];
        if (result < 0) return -1;
        return (int) (result % MOD);
    }
}
