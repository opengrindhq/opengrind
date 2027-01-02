class Solution {
    public int findUnpaired(int[] nums, int k) {
        int n = nums.length;
        for (int i = 0; i < n; i++) {
            int partner = nums[i] ^ k;
            int j = 0;
            while (j < n && nums[j] != partner) j++;
            if (j == n) return nums[i];
        }
        return -1;
    }
}
