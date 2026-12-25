class Solution {
    public long gridGame(int[][] grid) {
        int[] top = grid[0], bottom = grid[1];
        int n = top.length;
        // The first robot drops from the top row to the bottom row at column j. The second robot then
        // gets the larger of: the top points right of j, or the bottom points left of j.
        long topRight = 0;
        for (int v : top) topRight += v;
        long bottomLeft = 0;
        long best = Long.MAX_VALUE;
        for (int j = 0; j < n; j++) {
            topRight -= top[j];
            long second = Math.max(topRight, bottomLeft);
            best = Math.min(best, second);
            bottomLeft += bottom[j];
        }
        return best;
    }
}
