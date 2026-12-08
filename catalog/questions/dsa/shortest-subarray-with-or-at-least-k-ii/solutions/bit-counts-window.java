class Solution {
    public int minimumSubarrayLength(int[] nums, int k) {
        int[] bitCount = new int[31];
        int best = -1, left = 0;
        for (int right = 0; right < nums.length; right++) {
            for (int b = 0; b < 31; b++) {
                if ((nums[right] >> b & 1) == 1) {
                    bitCount[b]++;
                }
            }
            while (left <= right) {
                int value = 0;
                for (int b = 0; b < 31; b++) {
                    if (bitCount[b] > 0) {
                        value |= 1 << b;
                    }
                }
                if (value < k) {
                    break;
                }
                int length = right - left + 1;
                if (best == -1 || length < best) {
                    best = length;
                }
                for (int b = 0; b < 31; b++) {
                    if ((nums[left] >> b & 1) == 1) {
                        bitCount[b]--;
                    }
                }
                left++;
            }
        }
        return best;
    }
}
