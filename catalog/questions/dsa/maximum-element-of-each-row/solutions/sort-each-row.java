class Solution {
    public int[] maxEachRow(int[][] grid) {
        int[] result = new int[grid.length];
        for (int i = 0; i < grid.length; i++) {
            int[] ordered = grid[i].clone(); // a copy: the input stays as it was
            Arrays.sort(ordered);
            int best = ordered[ordered.length - 1];
            result[i] = best;
        }
        return result;
    }
}
