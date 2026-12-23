class Solution {
    public int numberOfSubarrays(int[] nums, int k) {
        int count = 0;
        for (int start = 0; start < nums.length; start++) {
            int odd = 0;
            for (int end = start; end < nums.length; end++) {
                odd += nums[end] % 2; // how many odd numbers the piece from start to end holds
                if (odd == k) {
                    count++;
                } else if (odd > k) {
                    break;
                }
            }
        }
        return count;
    }
}
