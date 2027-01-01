class Solution {
    public int[] constructTransformedArray(int[] nums) {
        int n = nums.length;
        int[] result = new int[n];
        for (int i = 0; i < n; i++) {
            int left = Math.abs(nums[i]);  // steps left to take
            int at = i;
            while (left > 0) {
                left--;
                if (nums[i] > 0) {
                    at = at == n - 1 ? 0 : at + 1;  // past the last position comes position 0
                } else {
                    at = at == 0 ? n - 1 : at - 1;  // before position 0 comes the last position
                }
            }
            result[i] = nums[at];
        }
        return result;
    }
}
