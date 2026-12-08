class Solution {
    public int countPairs(int[] deliciousness) {
        final long MOD = 1000000007L;
        Map<Integer, Integer> seen = new HashMap<>();
        long total = 0;
        for (int value : deliciousness) {
            // Sums are at most 2^21, so the powers 2^0 up to 2^21 cover every case.
            for (int k = 0; k <= 21; k++) {
                total += seen.getOrDefault((1 << k) - value, 0);
            }
            seen.merge(value, 1, Integer::sum);
        }
        return (int) (total % MOD);
    }
}
