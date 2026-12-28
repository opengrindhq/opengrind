import java.util.ArrayDeque;
import java.util.Deque;

class Solution {
    public int numberOfPaths(int[][] grid, int k) {
        final long MOD = 1_000_000_007L;
        int m = grid.length;
        int n = grid[0].length;
        long count = 0;
        // Each entry is a cell to walk next and the sum of the route up to, but not including, it.
        Deque<int[]> stack = new ArrayDeque<>();
        stack.push(new int[] {0, 0, 0});
        while (!stack.isEmpty()) {
            int[] entry = stack.pop();
            int i = entry[0];
            int j = entry[1];
            int total = entry[2] + grid[i][j];
            if (i == m - 1 && j == n - 1) {
                int leftOver = total % k;
                if (leftOver == 0) count++;
                continue;
            }
            if (i + 1 < m) stack.push(new int[] {i + 1, j, total});
            if (j + 1 < n) stack.push(new int[] {i, j + 1, total});
        }
        return (int) (count % MOD);
    }
}
