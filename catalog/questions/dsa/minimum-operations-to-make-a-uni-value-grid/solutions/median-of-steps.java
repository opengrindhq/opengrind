class Solution {
    public int minOperations(int[][] grid, int x) {
        int remainder = grid[0][0] % x;
        int count = 0;
        for (int[] row : grid) count += row.length;
        int[] steps = new int[count];
        int k = 0;
        for (int[] row : grid) {
            for (int v : row) {
                if (v % x != remainder) return -1;
                steps[k++] = v / x;
            }
        }
        Arrays.sort(steps);
        int middle = steps[steps.length / 2];
        long total = 0;
        for (int s : steps) total += Math.abs(s - middle);
        return (int) total;
    }
}
