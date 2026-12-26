class Solution {
    public int countDistinctSubsets(int[] arr) {
        final long MOD = 1000000007L;
        Map<Integer, Integer> counts = new HashMap<>();
        for (int x : arr) counts.merge(x, 1, Integer::sum);
        long ways = 1;
        for (int c : counts.values()) {
            int options = c + 1;
            ways = ways * options % MOD;
        }
        return (int) ways;
    }
}
