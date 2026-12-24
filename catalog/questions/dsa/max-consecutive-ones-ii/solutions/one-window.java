class Solution {
    public int findMaxOnes(int[] nums) {
        int left = 0, zeros = 0, best = 0;
        for (int right = 0; right < nums.length; right++) {
            if (nums[right] == 0) zeros++;
            while (zeros > 1) {
                if (nums[left] == 0) zeros--;
                left++;
            }
            int length = right - left + 1;
            best = Math.max(best, length);
        }
        return best;
    }
}
