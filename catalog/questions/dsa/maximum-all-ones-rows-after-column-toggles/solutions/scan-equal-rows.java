class Solution {
    public int maxFullRows(int[][] matrix, int k) {
        int best = 0;
        for (int[] row : matrix) {
            int zeros = 0;
            for (int cell : row) {
                if (cell == 0) zeros++;
            }
            if (zeros <= k && (k - zeros) % 2 == 0) {
                int same = 0;
                for (int[] other : matrix) {
                    if (Arrays.equals(other, row)) same++;
                }
                best = Math.max(best, same);
            }
        }
        return best;
    }
}
