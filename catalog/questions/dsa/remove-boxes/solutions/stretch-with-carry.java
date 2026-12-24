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
        // The front block goes now.
        int block = carried + 1;
        int score = block * block;
        int rest = solve(boxes, memo, left + 1, right, 0);
        int alone = score + rest;
        int best = alone;
        // Or it waits for a later box of its colour, and everything between is cleared first.
        for (int mid = left + 1; mid <= right; mid++) {
            if (boxes[mid] == boxes[left]) {
                int between = solve(boxes, memo, left + 1, mid - 1, 0);
                int joined = solve(boxes, memo, mid, right, block);
                int together = between + joined;
                best = Math.max(best, together);
            }
        }
        memo[left][right][carried] = best;
        return best;
    }
}
