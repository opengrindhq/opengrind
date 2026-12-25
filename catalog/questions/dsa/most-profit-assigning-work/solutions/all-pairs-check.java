class Solution {
    public int maxProfitAssignment(int[] difficulty, int[] profit, int[] worker) {
        int total = 0;
        for (int ability : worker) {
            int best = 0;
            for (int i = 0; i < difficulty.length; i++) {
                if (difficulty[i] <= ability) best = Math.max(best, profit[i]);
            }
            total += best;
        }
        return total;
    }
}
