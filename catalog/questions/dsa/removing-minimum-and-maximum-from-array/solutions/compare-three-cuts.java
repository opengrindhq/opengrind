class Solution {
    public int minimumDeletions(int[] nums) {
        int n = nums.length;
        // Positions of the smallest and the largest value so far.
        int low = 0;
        int high = 0;
        for (int i = 1; i < n; i++) {
            if (nums[i] < nums[low]) low = i;
            if (nums[i] > nums[high]) high = i;
        }
        int first = Math.min(low, high);
        int second = Math.max(low, high);
        int fromFront = second + 1;
        int fromBack = n - first;
        int oneEachEnd = (first + 1) + (n - second);
        int fewest = Math.min(Math.min(fromFront, fromBack), oneEachEnd);
        return fewest;
    }
}
