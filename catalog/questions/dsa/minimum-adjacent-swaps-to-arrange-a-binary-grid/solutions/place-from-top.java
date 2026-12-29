class Solution {
    public int minSwaps(int[][] grid) {
        int n = grid.length;
        // zeros[r]: how many zeros row r ends with.
        List<Integer> zeros = new ArrayList<>();
        for (int r = 0; r < n; r++) {
            int count = 0;
            while (count < n && grid[r][n - 1 - count] == 0) {
                count++;
            }
            zeros.add(count);
        }
        int swaps = 0;
        for (int i = 0; i < n; i++) {
            int need = n - 1 - i;
            int j = i;
            while (j < n && zeros.get(j) < need) {
                j++;
            }
            if (j == n) {
                return -1;
            }
            // Move the row up one neighbour at a time; each move is one swap, and the rows it passes shift down.
            int moves = j - i;
            swaps += moves;
            int row = zeros.remove(j);
            zeros.add(i, row);
        }
        return swaps;
    }
}
