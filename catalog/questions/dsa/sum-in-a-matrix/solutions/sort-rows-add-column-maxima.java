class Solution {
    public int matrixSum(int[][] nums) {
        // Arrays.sort puts the smallest first, so column j is read from the back of each row.
        int[][] rows = new int[nums.length][];
        int width = 0;
        for (int r = 0; r < nums.length; r++) {
            rows[r] = nums[r].clone();
            Arrays.sort(rows[r]);
            width = Math.max(width, rows[r].length);
        }
        int score = 0;
        for (int j = 0; j < width; j++) {
            int best = 0;
            for (int[] row : rows) {
                if (j < row.length) {
                    best = Math.max(best, row[row.length - 1 - j]);
                }
            }
            score += best;
        }
        return score;
    }
}
