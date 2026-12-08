class Solution {
    public long countPairsWithWeightedSum(int[] values, int x, int y, int total) {
        HashMap<Integer, Long> seen = new HashMap<>();
        long count = 0;
        for (int v : values) {
            count += seen.getOrDefault(total - v * y, 0L);
            seen.merge(v * x, 1L, Long::sum);
        }
        return count;
    }
}
