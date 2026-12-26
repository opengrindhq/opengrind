class Solution {
    public int minOperations(int[][] grid, int x) {
        int remainder = grid[0][0] % x;
        int count = 0;
        for (int[] row : grid) count += row.length;
        int[] steps = new int[count];
        int k = 0;
        for (int[] row : grid) {
            for (int v : row) {
                int leftover = v % x;
                // A move never changes a remainder, so these two cells can't meet.
                if (leftover != remainder) return -1;
                steps[k++] = v / x;
            }
        }
        Arrays.sort(steps);
        int middle = steps.length / 2;
        int target = steps[middle];
        int total = 0;
        for (int s : steps) {
            int moves = Math.abs(s - target);
            total += moves;
        }
        return total;
    }
}
