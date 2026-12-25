class Solution {
    public int minimumSize(int[] nums, int maxOperations) {
        int low = 1, high = 1;
        for (int bag : nums) high = Math.max(high, bag);
        while (low < high) {
            int mid = low + (high - low) / 2;
            long needed = splitsNeeded(nums, mid);
            if (needed <= maxOperations) high = mid;  // mid fits, so every bigger limit does too; mid may still be the smallest
            else low = mid + 1;  // mid needs too many splits, so every smaller limit does too
        }
        return low;
    }

    // A bag cut into pieces of at most limit balls needs (bag - 1) / limit splits.
    private long splitsNeeded(int[] nums, int limit) {
        long total = 0;
        for (int bag : nums) total += (bag - 1) / limit;
        return total;
    }
}
