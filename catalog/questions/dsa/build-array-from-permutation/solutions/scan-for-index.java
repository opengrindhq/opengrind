class Solution {
    public int[] buildArray(int[] nums) {
        int n = nums.length;
        int[] ans = new int[n];
        for (int i = 0; i < n; i++) {
            int named = nums[i];
            for (int j = 0; j < n; j++) {
                if (j == named) {
                    ans[i] = nums[j];
                    break;
                }
            }
        }
        return ans;
    }
}
