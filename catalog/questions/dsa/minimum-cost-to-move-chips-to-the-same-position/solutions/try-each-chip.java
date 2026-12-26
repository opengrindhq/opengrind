class Solution {
    public int minCostToMoveChips(int[] position) {
        int best = position.length;
        for (int target : position) {
            int cost = 0;
            for (int p : position) {
                int distance = Math.abs(p - target);
                int pay = distance % 2; // moves of 2 are free, so only a leftover step is paid
                cost += pay;
            }
            best = Math.min(best, cost);
        }
        return best;
    }
}
