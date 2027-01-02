class Solution {
    public long maximumOr(int[] nums, int k) {
        int n = nums.length;
        long best = 0;
        for (int i = 0; i < n; i++) {
            long others = 0;
            for (int j = 0; j < n; j++) {
                if (j != i) {
                    others |= nums[j];
                }
            }
            // Shifted as a 64-bit number: the result can pass 32 bits.
            long doubled = (long) nums[i] << k;
            long candidate = others | doubled;
            best = Math.max(best, candidate);
        }
        return best;
    }
}
