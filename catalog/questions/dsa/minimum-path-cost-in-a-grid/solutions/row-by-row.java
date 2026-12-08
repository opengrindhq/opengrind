class Solution {
    public int minPathCost(int[][] grid, int[][] moveCost) {
        int m = grid.length, n = grid[0].length;
        int[] cost = grid[0].clone();
        for (int r = 1; r < m; r++) {
            int[] next = new int[n];
            for (int j = 0; j < n; j++) {
                int best = Integer.MAX_VALUE;
                for (int i = 0; i < n; i++)
                    best = Math.min(best, cost[i] + moveCost[grid[r - 1][i]][j]);
                next[j] = best + grid[r][j];
            }
            cost = next;
        }
        int answer = Integer.MAX_VALUE;
        for (int c : cost) answer = Math.min(answer, c);
        return answer;
    }
}
