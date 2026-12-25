class Solution {
    public int[][] buildMatrix(int k, int[][] rowConditions, int[][] colConditions) {
        int[] rows = orderOf(k, rowConditions);
        int[] cols = orderOf(k, colConditions);
        if (rows == null || cols == null) return new int[0][0];
        int[] rowOf = new int[k + 1];
        int[] colOf = new int[k + 1];
        for (int i = 0; i < k; i++) {
            rowOf[rows[i]] = i;
            colOf[cols[i]] = i;
        }
        int[][] grid = new int[k][k];
        for (int v = 1; v <= k; v++) {
            int row = rowOf[v], col = colOf[v];
            grid[row][col] = v;
        }
        return grid;
    }

    private int[] orderOf(int k, int[][] conditions) {
        boolean[] taken = new boolean[k + 1];
        int[] order = new int[k];
        for (int round = 0; round < k; round++) {
            // Read every rule again: a number waits while one that must come before it is not taken.
            boolean[] waits = new boolean[k + 1];
            for (int[] rule : conditions) {
                if (!taken[rule[0]]) waits[rule[1]] = true;
            }
            int number = 1;
            while (number <= k && (taken[number] || waits[number])) number++;
            if (number > k) return null;  // every number left waits, so the rules loop
            taken[number] = true;
            order[round] = number;
        }
        return order;
    }
}
