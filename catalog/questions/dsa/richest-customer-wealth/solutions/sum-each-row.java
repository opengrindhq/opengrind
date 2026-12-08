class Solution {
    public int maximumWealth(int[][] accounts) {
        int best = 0;
        for (int[] row : accounts) {
            int total = 0;
            for (int balance : row) {
                total += balance;
            }
            best = Math.max(best, total);
        }
        return best;
    }
}
