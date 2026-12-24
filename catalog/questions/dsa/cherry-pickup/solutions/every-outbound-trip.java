import java.util.*;

class Solution {
    private static final int NONE = -10000;  // no path reaches the cell: so low that no cherries can lift it to zero

    // Most cherries on one right-or-down path from the top-left to the bottom-right, thorns blocked.
    // Below zero when every such path is blocked. best[c] is for the c-th cell of the row being filled, from 1.
    private int bestReturn(int[][] grid) {
        int n = grid.length;
        int[] best = new int[n + 1];
        Arrays.fill(best, NONE);
        best[1] = 0;
        for (int[] row : grid)
            for (int c = 1; c <= n; c++)
                best[c] = row[c - 1] == -1 ? NONE : Math.max(best[c], best[c - 1]) + row[c - 1];
        return best[n];
    }

    // Moves to the next choice of which moves go down. False when there is none left.
    private boolean nextChoice(int[] downs, int moves) {
        int k = downs.length, i = k - 1;
        while (i >= 0 && downs[i] == moves - k + i) i--;
        if (i < 0) return false;
        downs[i]++;
        for (int j = i + 1; j < k; j++) downs[j] = downs[j - 1] + 1;
        return true;
    }

    public int cherryPickup(int[][] grid) {
        int n = grid.length;
        int answer = 0;
        int[] downs = new int[n - 1];
        for (int i = 0; i < n - 1; i++) downs[i] = i;
        do {
            int r = 0, c = 0, next = 0;
            List<int[]> trip = new ArrayList<>();
            trip.add(new int[]{0, 0});
            for (int t = 0; t < 2 * n - 2; t++) {
                if (next < n - 1 && downs[next] == t) {
                    r++;
                    next++;
                } else {
                    c++;
                }
                trip.add(new int[]{r, c});
            }
            boolean blocked = false;
            for (int[] cell : trip) blocked = blocked || grid[cell[0]][cell[1]] == -1;
            if (blocked) continue;
            int[][] after = new int[n][];
            for (int row = 0; row < n; row++) after[row] = grid[row].clone();
            int picked = 0;
            for (int[] cell : trip) {
                picked += after[cell[0]][cell[1]];
                after[cell[0]][cell[1]] = 0;
            }
            int back = bestReturn(after);
            if (back >= 0) {
                int total = picked + back;
                answer = Math.max(answer, total);
            }
        } while (nextChoice(downs, 2 * n - 2));
        return answer;
    }
}
