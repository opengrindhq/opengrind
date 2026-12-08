class Solution {
    public int longestNiceSubarray(int[] nums) {
        int best = 0, left = 0, used = 0;
        for (int right = 0; right < nums.length; right++) {
            // The window's values share no bits, so XOR removes exactly the leftmost value's bits.
            while ((used & nums[right]) != 0) {
                used ^= nums[left];
                left++;
            }
            used |= nums[right];
            best = Math.max(best, right - left + 1);
        }
        return best;
    }
}
