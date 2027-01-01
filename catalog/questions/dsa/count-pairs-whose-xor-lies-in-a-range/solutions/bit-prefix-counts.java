class Solution {
    public int countPairs(int[] nums, int low, int high) {
        long belowHigh = pairsBelow(nums, high + 1);
        long belowLow = pairsBelow(nums, low);
        return (int) (belowHigh - belowLow);
    }

    // An XOR is below `limit` when, at the first digit where they differ, the limit has a 1 and the XOR a 0.
    // So for each 1 in the limit, count the XORs that match the limit before it and have a 0 there.
    private long pairsBelow(int[] nums, int limit) {
        long total = 0;
        for (int b = 15; b >= 0; b--) {  // every limit here is below 2^16
            int digit = (limit >> b) & 1;
            if (digit == 0) continue;
            int want = (limit >> b) ^ 1;  // the first digits such an XOR has
            HashMap<Integer, Long> counts = new HashMap<>();  // how many numbers share each set of first digits
            for (int v : nums) counts.merge(v >> b, 1L, Long::sum);
            long found = 0;
            if (want == 0) {
                for (long c : counts.values()) found += c * (c - 1) / 2;
            } else {
                for (Map.Entry<Integer, Long> entry : counts.entrySet()) {
                    found += entry.getValue() * counts.getOrDefault(entry.getKey() ^ want, 0L);
                }
                found /= 2;  // each pair was met from both sides
            }
            total += found;
        }
        return total;
    }
}
