class Solution {
    public int shortestSubarray(int[] nums, int k) {
        int best = -1;
        for (int start = 0; start < nums.length; start++) {
            // A total can pass 32-bit limits, so use 64 bits.
            long total = 0;
            // The length of the shortest run from this start that reaches k. 0 means none has.
            int length = 0;
            for (int end = start; end < nums.length; end++) {
                total += nums[end];
                if (total >= k && length == 0) {
                    length = end - start + 1;
                }
            }
            if (length > 0 && (best == -1 || length < best)) {
                best = length;
            }
        }
        return best;
    }
}
