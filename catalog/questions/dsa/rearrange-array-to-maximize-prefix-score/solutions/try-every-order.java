class Solution {
    private int[] nums;
    private int[] order;
    private boolean[] used;
    private int best = 0;

    public int maxScore(int[] nums) {
        this.nums = nums;
        order = new int[nums.length];
        used = new boolean[nums.length];
        place(0);
        return best;
    }

    private void place(int spot) {
        if (spot == nums.length) {
            best = Math.max(best, countPositive());
            return;
        }
        for (int i = 0; i < nums.length; i++) {
            if (used[i]) continue;
            used[i] = true;
            order[spot] = nums[i];
            place(spot + 1);
            used[i] = false;
        }
    }

    private int countPositive() {
        long[] totals = new long[order.length];
        long sum = 0;
        for (int i = 0; i < order.length; i++) {
            sum += order[i];
            totals[i] = sum;
        }
        int score = 0;
        for (long total : totals) {
            if (total > 0) score++;
        }
        return score;
    }
}
