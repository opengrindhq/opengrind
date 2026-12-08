class Solution {
    public int minCostToLevel(int[] nums, int cost1, int cost2) {
        long n = nums.length;
        long low = Long.MAX_VALUE;
        long high = Long.MIN_VALUE;
        long total = 0;
        for (int v : nums) {
            low = Math.min(low, v);
            high = Math.max(high, v);
            total += v;
        }
        List<Long> targets = new ArrayList<>(Arrays.asList(high, high + 1, high + 2));
        if (n >= 3) {
            long boundary = Math.max(high, ceilDiv(total - 2 * low, n - 2));
            for (long t = boundary - 1; t <= boundary + 2; t++) targets.add(t);
        }
        long best = Long.MAX_VALUE;
        for (long t : targets) {
            if (t >= high) best = Math.min(best, levelCost(t, n, total, low, cost1, cost2));
        }
        return (int) (best % 1_000_000_007L);
    }

    private static long ceilDiv(long a, long b) {
        return a >= 0 ? (a + b - 1) / b : a / b;
    }

    private static long levelCost(long target, long n, long total, long low, long cost1, long cost2) {
        long need = n * target - total;
        long biggest = target - low;
        if (cost2 >= 2 * cost1) return need * cost1;
        long pairs = Math.min(need / 2, need - biggest);
        return need * cost1 - pairs * (2 * cost1 - cost2);
    }
}
