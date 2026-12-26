class Solution {
    public long countPairsWithSum(int[] nums, long target) {
        Map<Long, Long> seen = new HashMap<>(); // value -> copies so far
        long count = 0;
        for (int x : nums) {
            long partner = target - x;
            // Each earlier copy of the partner makes one pair with this position.
            long matches = seen.getOrDefault(partner, 0L);
            count += matches;
            // The value joins the table only after the lookup, so it never pairs with itself.
            seen.merge((long) x, 1L, Long::sum);
        }
        return count;
    }
}
