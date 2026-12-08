class Solution {
    public int maxNumberOfAlloys(int n, int k, int budget, int[][] composition, int[] stock, int[] cost) {
        long top = 0;
        for (int s : stock) top = Math.max(top, s);
        long best = 0;
        for (int[] machine : composition) {
            long low = 0, high = top + budget + 1;
            while (high - low > 1) {
                long mid = (low + high) / 2;
                if (affordable(machine, stock, cost, budget, mid)) low = mid;
                else high = mid;
            }
            best = Math.max(best, low);
        }
        return (int) best;
    }

    private boolean affordable(int[] machine, int[] stock, int[] cost, int budget, long count) {
        long total = 0;
        for (int j = 0; j < machine.length; j++) {
            long missing = count * machine[j] - stock[j];
            if (missing > 0) {
                total += missing * cost[j];
                if (total > budget) return false;
            }
        }
        return true;
    }
}
