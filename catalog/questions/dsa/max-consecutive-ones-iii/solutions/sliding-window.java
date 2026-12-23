class Solution {
    public int longestOnes(int[] nums, int k) {
        int best = 0, left = 0, zeros = 0;
        for (int right = 0; right < nums.length; right++) {
            int value = nums[right];
            if (value == 0) zeros++;
            while (zeros > k) {
                if (nums[left] == 0) zeros--;
                left++;
            }
            int length = right - left + 1;
            best = Math.max(best, length);
        }
        return best;
    }
}
