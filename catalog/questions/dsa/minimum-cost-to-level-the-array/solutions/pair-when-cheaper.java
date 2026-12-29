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
        Set<Long> levels = new TreeSet<>(Arrays.asList(high, high + 1, high + 2));
        if (n >= 3) {
            // the first level where the lowest value needs no more than all the others together
            long boundary = Math.max(high, (total - 2 * low + n - 3) / (n - 2));
            for (long level = boundary - 1; level <= boundary + 2; level++) levels.add(level);
        }

        long best = Long.MAX_VALUE;
        for (long level : levels) {
            if (level < high) continue;
            long need = n * level - total;
            long biggest = level - low;
            long rest = need - biggest;
            long pairs = cost2 < 2L * cost1 ? Math.min(need / 2, rest) : 0;
            long singles = need - 2 * pairs;
            long price = pairs * cost2 + singles * cost1;
            best = Math.min(best, price);
        }
        return (int) (best % 1_000_000_007L);
    }
}
