class Solution {
    public int removeBoxes(int[] boxes) {
        int n = boxes.length;
        int[][][] memo = new int[n][n][n + 1];
        for (int[][] plane : memo) {
            for (int[] row : plane) {
                Arrays.fill(row, -1);
            }
        }
        return solve(boxes, memo, 0, n - 1, 0);
    }

    private int solve(int[] boxes, int[][][] memo, int left, int right, int carried) {
        if (left > right) return 0;
        while (left < right && boxes[left + 1] == boxes[left]) {
            left++;
            carried++;
        }
        if (memo[left][right][carried] >= 0) return memo[left][right][carried];
        int best = (carried + 1) * (carried + 1) + solve(boxes, memo, left + 1, right, 0);
        for (int mid = left + 1; mid <= right; mid++) {
            if (boxes[mid] == boxes[left]) {
                best = Math.max(best, solve(boxes, memo, left + 1, mid - 1, 0)
                        + solve(boxes, memo, mid, right, carried + 1));
            }
        }
        memo[left][right][carried] = best;
        return best;
    }
}
