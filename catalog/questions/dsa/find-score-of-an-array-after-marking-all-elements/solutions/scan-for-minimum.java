class Solution {
    public long findScore(int[] nums) {
        int n = nums.length;
        boolean[] marked = new boolean[n];
        long score = 0;
        while (!allTrue(marked)) {
            int best = -1;
            for (int i = 0; i < n; i++) {
                if (!marked[i] && (best == -1 || nums[i] < nums[best])) {
                    best = i;
                }
            }
            score += nums[best];
            for (int j = Math.max(0, best - 1); j <= Math.min(n - 1, best + 1); j++) {
                marked[j] = true;
            }
        }
        return score;
    }

    private boolean allTrue(boolean[] marked) {
        for (boolean mark : marked) {
            if (!mark) return false;
        }
        return true;
    }
}
