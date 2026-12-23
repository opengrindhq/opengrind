class Solution {
    public int upperBound(int[] nums, int x) {
        int low = 0, high = nums.length;
        while (low < high) {
            int mid = low + (high - low) / 2;
            int value = nums[mid];
            if (value > x) high = mid;  // mid may be the answer, nothing after it can be
            else low = mid + 1;  // neither mid nor anything before it is greater
        }
        return low;
    }
}
