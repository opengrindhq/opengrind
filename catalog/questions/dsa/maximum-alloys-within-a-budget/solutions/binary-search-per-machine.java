class Solution {
    public int maxNumberOfAlloys(int n, int k, int budget, int[][] composition, int[] stock, int[] cost) {
        long limit = budget + 1;
        for (int s : stock) limit = Math.max(limit, (long) s + budget + 1);
        long best = 0;
        for (int i = 0; i < k; i++) {
            long low = 0, high = limit;
            while (high - low > 1) {
                long mid = (low + high) / 2;
                long total = price(composition[i], stock, cost, mid);
                if (total <= budget) low = mid;
                else high = mid;
            }
            long makes = low;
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
