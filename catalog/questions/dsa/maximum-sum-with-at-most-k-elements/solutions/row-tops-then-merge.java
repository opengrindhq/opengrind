class Solution {
    public long maxSum(int[][] grid, int[] limits, int k) {
        List<Integer> offers = new ArrayList<>();
        for (int i = 0; i < grid.length; i++) {
            int[] row = grid[i].clone();
            Arrays.sort(row);
            for (int j = 0; j < limits[i]; j++) {
                offers.add(row[row.length - 1 - j]);
            }
        }
        offers.sort(Collections.reverseOrder());
        long total = 0;
        for (int j = 0; j < k; j++) total += offers.get(j);
        return total;
    }
}
