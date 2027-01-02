class Solution {
    public int maxNumberOfAlloys(int n, int k, int budget, int[][] composition, int[] stock, int[] cost) {
        long best = 0;
        for (int i = 0; i < k; i++) {
            long makes = 0;
            while (true) {
                long count = makes + 1;
                long total = price(composition[i], stock, cost, count);
                if (total > budget) break;
                makes = count;
            }
            best = Math.max(best, makes);
        }
        return (int) best;
    }

    private long price(int[] machine, int[] stock, int[] cost, long count) {
        long total = 0;
        for (int j = 0; j < machine.length; j++) {
            long missing = count * machine[j] - stock[j];
            if (missing > 0) total += missing * cost[j];
        }
        return total;
    }
}
