class Solution {
    public int smallestDistancePair(int[] nums, int k) {
        int smallest = nums[0], largest = nums[0];
        for (int value : nums) {
            smallest = Math.min(smallest, value);
            largest = Math.max(largest, value);
        }
        int lo = 0, hi = largest - smallest;
        while (lo < hi) {
            int mid = lo + (hi - lo) / 2;
            int pairs = 0;
            for (int i = 0; i < nums.length; i++)
                for (int j = i + 1; j < nums.length; j++)
                    if (Math.abs(nums[i] - nums[j]) <= mid) pairs++;
            if (pairs >= k) hi = mid;
            else lo = mid + 1;
        }
        return lo;
    }
}
