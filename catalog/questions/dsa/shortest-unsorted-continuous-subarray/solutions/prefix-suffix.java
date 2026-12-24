class Solution {
    public int findUnsortedSubarray(int[] nums) {
        int n = nums.length;
        int right = -1;
        int biggest = nums[0];
        for (int i = 0; i < n; i++) {
            if (nums[i] < biggest) right = i;
            biggest = Math.max(biggest, nums[i]);
        }
        if (right == -1) return 0;

        int left = -1;
        int smallest = nums[n - 1];
        for (int j = n - 1; j >= 0; j--) {
            if (nums[j] > smallest) left = j;
            smallest = Math.min(smallest, nums[j]);
        }
        return right - left + 1;
    }
}
