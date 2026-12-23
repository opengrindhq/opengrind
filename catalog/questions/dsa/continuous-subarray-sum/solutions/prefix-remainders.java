class Solution {
    public boolean checkSubarraySum(int[] nums, int k) {
        // Remainder -> first index where the running total left it; -1 is before the list.
        Map<Long, Integer> firstSeen = new HashMap<>();
        firstSeen.put(0L, -1);
        long total = 0;
        for (int i = 0; i < nums.length; i++) {
            total += nums[i];
            long remainder = total % k;
            if (!firstSeen.containsKey(remainder)) firstSeen.put(remainder, i);
            int first = firstSeen.get(remainder);
            int length = i - first;  // how many numbers were added since then; 0 when the remainder is new
            if (length >= 2) return true;
        }
        return false;
    }
}
