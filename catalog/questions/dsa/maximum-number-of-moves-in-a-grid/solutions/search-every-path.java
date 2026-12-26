import java.util.ArrayDeque;
import java.util.Deque;

class Solution {
    public int maxMoves(int[][] grid) {
        int rows = grid.length, cols = grid[0].length;
        int best = 0;
        for (int start = 0; start < rows; start++) {
            Deque<int[]> stack = new ArrayDeque<>();
            stack.push(new int[] {start, 0, 0});  // (row, column, steps so far)
            while (!stack.isEmpty()) {
                int[] top = stack.pop();
                int r = top[0], c = top[1], steps = top[2];
                int here = grid[r][c];
                best = Math.max(best, steps);
                if (c + 1 == cols) continue;
                for (int nr = r - 1; nr <= r + 1; nr++) {
                    if (nr >= 0 && nr < rows && grid[nr][c + 1] > here) {
                        stack.push(new int[] {nr, c + 1, steps + 1});
                    }
                }
            }
        }
        return best;
    }
}
