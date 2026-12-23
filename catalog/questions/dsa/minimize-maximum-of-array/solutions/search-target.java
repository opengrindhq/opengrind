class Solution {
    public int minimizeArrayValue(int[] nums) {
        long low = 0, high = 0;
        for (int value : nums) {
            high = Math.max(high, value);
        }
        while (low < high) {
            long mid = (low + high) / 2;
            long total = 0;
            boolean fits = true;
            for (int size = 1; size <= nums.length; size++) {
                total += nums[size - 1];
                long room = mid * size;  // the most the first `size` values may hold between them
                if (total > room) {
                    fits = false;
                    break;
                }
            }
            if (fits) {
                high = mid;  // mid fits, so every higher target does too; mid may still be the lowest
            } else {
                low = mid + 1;  // mid is too low, so every lower target is too
            }
        }
        return (int) low;
    }
}
