class Solution {
    public int sumOfGoodNumbers(int[] nums, int k) {
        int n = nums.length;
        int total = 0;
        for (int i = 0; i < n; i++) {
            int before = i - k;
            int after = i + k;
            boolean beforeOk = before < 0 || nums[i] > nums[before];
            boolean afterOk = after >= n || nums[i] > nums[after];
            if (beforeOk && afterOk) total += nums[i];
        }
        return total;
    }
}
