class Solution {
    public int smallestXorSum(int[] nums1, int[] nums2) {
        int n = nums1.length;
        int full = 1 << n;
        // best[mask]: the least XOR sum of pairing the first few nums1 values with exactly the nums2 values in mask.
        int[] best = new int[full];
        java.util.Arrays.fill(best, Integer.MAX_VALUE);
        best[0] = 0;
        for (int mask = 0; mask < full; mask++) {
            if (best[mask] == Integer.MAX_VALUE) continue;
            int i = Integer.bitCount(mask);  // the next nums1 value to pair
            if (i == n) continue;
            for (int j = 0; j < n; j++) {
                if (((mask >> j) & 1) == 0) {
                    int nxt = mask | (1 << j);
                    int added = nums1[i] ^ nums2[j];
                    int cost = best[mask] + added;
                    int held = best[nxt];
                    int kept = Math.min(held, cost);
                    best[nxt] = kept;
                }
            }
        }
        return best[full - 1];
    }
}
