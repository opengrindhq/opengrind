class Solution {
    public long countSubarrays(int[] nums, int minK, int maxK) {
        long total = 0;
        long bad = -1;      // last index holding a value outside the bounds
        long lastMin = -1;  // last index holding minK
        long lastMax = -1;  // last index holding maxK
        for (int r = 0; r < nums.length; r++) {
            int x = nums[r];
            if (x < minK || x > maxK) bad = r;
            if (x == minK) lastMin = r;
            if (x == maxK) lastMax = r;
            // Runs ending at r start after bad, and no later than the earlier of the two bound positions.
            long earliest = Math.min(lastMin, lastMax);
            long starts = Math.max(0L, earliest - bad);
            total += starts;
        }
        return total;
    }
}
