class Solution {
    private int[][] grid;
    private int[][] moveCost;

    public int minPathCost(int[][] grid, int[][] moveCost) {
        this.grid = grid;
        this.moveCost = moveCost;
        int answer = Integer.MAX_VALUE;
        for (int value : grid[0]) answer = Math.min(answer, cheapestFrom(0, value));
        return answer;
    }

    // The least total from the cell in row r that holds value, down to the bottom row.
    private int cheapestFrom(int r, int value) {
        int m = grid.length, n = grid[0].length;
        if (r == m - 1) return value;
        int wayOn = Integer.MAX_VALUE;
        for (int j = 0; j < n; j++) {
            int price = moveCost[value][j];
            wayOn = Math.min(wayOn, price + cheapestFrom(r + 1, grid[r + 1][j]));
        }
        int total = value + wayOn;
        return total;
    }
}
