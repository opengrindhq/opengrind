class Solution {
    public int countPairs(int[] deliciousness) {
        final long MOD = 1000000007L;
        Map<Integer, Integer> seen = new HashMap<>(); // score -> how many earlier dishes have it
        long total = 0;
        for (int value : deliciousness) {
            int found = 0;
            // Sums are at most 2^21, so the powers 2^0 up to 2^21 cover every case.
            for (int k = 0; k <= 21; k++) {
                int partner = (1 << k) - value;
                int matches = seen.getOrDefault(partner, 0);
                found += matches;
            }
            total += found;
            seen.merge(value, 1, Integer::sum);
        }
        return (int) (total % MOD);
    }
}
