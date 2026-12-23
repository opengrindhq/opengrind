class Solution {
    public int search(int[] nums, int target) {
        int low = 0, high = nums.length - 1;
        while (low <= high) {
            int mid = low + (high - low) / 2;
            int middle = nums[mid];
            if (middle == target) return mid;
            if (middle < target) low = mid + 1;  // everything up to mid is too small
            else high = mid - 1;  // everything from mid on is too big
        }
        return -1;
    }
}
