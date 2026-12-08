class Solution {
    public int minimumOperations(int[][] grid) {
        int rows = grid.length, cols = grid[0].length;
        int[][] counts = new int[cols][10];
        for (int[] row : grid) {
            for (int j = 0; j < cols; j++) counts[j][row[j]]++;
        }
        int[] best = new int[10];
        for (int v = 0; v < 10; v++) best[v] = rows - counts[0][v];
        for (int j = 1; j < cols; j++) {
            int cheapest = 0;
            for (int v = 1; v < 10; v++) {
                if (best[v] < best[cheapest]) cheapest = v;
            }
            int runnerUp = cheapest == 0 ? 1 : 0;
            for (int v = 0; v < 10; v++) {
                if (v != cheapest && best[v] < best[runnerUp]) runnerUp = v;
            }
            int[] next = new int[10];
            for (int v = 0; v < 10; v++) {
                int other = v == cheapest ? runnerUp : cheapest;
                next[v] = rows - counts[j][v] + best[other];
            }
            best = next;
        }
        int answer = best[0];
        for (int v = 1; v < 10; v++) answer = Math.min(answer, best[v]);
        return answer;
    }
}
