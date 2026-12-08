class Solution {
    public int countPairs(int[] nums, int low, int high) {
        return (int) (pairsBelow(nums, high + 1) - pairsBelow(nums, low));
    }

    // Pairs whose XOR is below `limit`. For each set bit b of the limit, count the pairs that match the limit
    // above b and have a 0 at b, by grouping the values after dropping their lowest b bits.
    private long pairsBelow(int[] nums, int limit) {
        long total = 0;
        for (int b = 0; b < 16; b++) {
            if (((limit >> b) & 1) == 0) continue;
            int want = (limit >> b) ^ 1;
            HashMap<Integer, Long> counts = new HashMap<>();
            for (int v : nums) counts.merge(v >> b, 1L, Long::sum);
            if (want == 0) {
                for (long c : counts.values()) total += c * (c - 1) / 2;
            } else {
                long ordered = 0;
                for (Map.Entry<Integer, Long> entry : counts.entrySet()) {
                    ordered += entry.getValue() * counts.getOrDefault(entry.getKey() ^ want, 0L);
                }
                total += ordered / 2;
            }
        }
        return total;
    }
}
