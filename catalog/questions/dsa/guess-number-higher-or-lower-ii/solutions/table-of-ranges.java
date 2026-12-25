class Solution {
    public int getMoneyAmount(int n) {
        // best[lo][hi] is the least money needed when the number is somewhere from lo to hi.
        int[][] best = new int[n + 2][n + 2];
        for (int length = 2; length <= n; length++) {
            for (int lo = 1; lo + length - 1 <= n; lo++) {
                int hi = lo + length - 1;
                int cheapest = Integer.MAX_VALUE;
                for (int x = lo; x <= hi; x++) {
                    int below = best[lo][x - 1];
                    int above = best[x + 1][hi];
                    int worst = x + Math.max(below, above);
                    cheapest = Math.min(cheapest, worst);
                }
                best[lo][hi] = cheapest;
            }
        }
        return best[1][n];
    }
}
