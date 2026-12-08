class Solution {
    public int minimumSize(int[] nums, int maxOperations) {
        int low = 1, high = 1;
        for (int bag : nums) high = Math.max(high, bag);
        while (low < high) {
            int mid = low + (high - low) / 2;
            if (splitsNeeded(nums, mid) <= maxOperations) high = mid;
            else low = mid + 1;
        }
        return low;
    }

    // A bag of size a split into pieces of at most limit needs (a - 1) / limit splits.
    private long splitsNeeded(int[] nums, int limit) {
        long total = 0;
        for (int bag : nums) total += (bag - 1) / limit;
        return total;
    }
}
