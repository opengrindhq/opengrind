class Solution {
    public int minimumDeletions(int[] nums) {
        int n = nums.length;
        int low = 0;
        int high = 0;
        for (int i = 1; i < n; i++) {
            if (nums[i] < nums[low]) low = i;
            if (nums[i] > nums[high]) high = i;
        }
        int first = Math.min(low, high);
        int second = Math.max(low, high);
        int oneEachEnd = (first + 1) + (n - second);
        return Math.min(Math.min(second + 1, n - first), oneEachEnd);
    }
}
