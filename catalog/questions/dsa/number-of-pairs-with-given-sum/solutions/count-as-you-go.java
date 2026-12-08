class Solution {
    public long countPairsWithSum(int[] nums, long target) {
        Map<Long, Long> seen = new HashMap<>();
        long count = 0;
        for (int x : nums) {
            // Earlier copies of the partner each make a pair with this position.
            count += seen.getOrDefault(target - x, 0L);
            // Recorded after the lookup, so a value never pairs with itself.
            seen.merge((long) x, 1L, Long::sum);
        }
        return count;
    }
}
