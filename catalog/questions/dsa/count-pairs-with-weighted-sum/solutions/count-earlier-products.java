class Solution {
    public long countPairsWithWeightedSum(int[] values, int x, int y, int total) {
        HashMap<Integer, Long> seen = new HashMap<>();
        long count = 0;
        for (int value : values) {
            int needed = total - value * y;
            long matches = seen.getOrDefault(needed, 0L);
            count += matches;
            int product = value * x;
            seen.merge(product, 1L, Long::sum);
        }
        return count;
    }
}
