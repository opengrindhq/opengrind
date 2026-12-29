class Solution {
    public int minPathCost(int[][] grid, int[][] moveCost) {
        int m = grid.length, n = grid[0].length;
        int[] cost = grid[0].clone();  // a walk that stops in the top row is just that cell
        for (int r = 1; r < m; r++) {
            int[] above = cost;  // the least total of a walk down to each cell of the row above
            cost = new int[n];
            for (int j = 0; j < n; j++) {
                int cheapest = Integer.MAX_VALUE;
                for (int i = 0; i < n; i++) {
                    int value = grid[r - 1][i];
                    int price = moveCost[value][j];  // set by the value left and the column landed in
                    int wayIn = above[i] + price;
                    cheapest = Math.min(cheapest, wayIn);
                }
                cost[j] = cheapest + grid[r][j];
            }
        }
        int answer = Integer.MAX_VALUE;
        for (int total : cost) answer = Math.min(answer, total);
        return answer;
    }
}
