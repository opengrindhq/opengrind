class Solution {
    public int minCapability(int[] nums, int k) {
        int low = Integer.MAX_VALUE, high = 0;
        for (int x : nums) {
            low = Math.min(low, x);
            high = Math.max(high, x);
        }
        while (low < high) {
            int mid = low + (high - low) / 2;
            // Rob the leftmost house within the limit, then skip its neighbour.
            int count = 0;
            int i = 0;
            while (i < nums.length) {
                int amount = nums[i];
                if (amount <= mid) {
                    count++;
                    i += 2;
                } else {
                    i++;
                }
            }
            if (count >= k) {
                high = mid;  // every bigger limit works too; mid may still be the smallest
            } else {
                low = mid + 1;  // mid is too small, so every smaller limit is too
            }
        }
        return low;
    }
}
