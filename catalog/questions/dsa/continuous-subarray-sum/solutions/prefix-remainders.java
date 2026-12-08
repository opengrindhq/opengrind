class Solution {
    public boolean checkSubarraySum(int[] nums, int k) {
        // Remainder -> earliest index where the running total had it; the empty prefix is index -1.
        Map<Long, Integer> firstSeen = new HashMap<>();
        firstSeen.put(0L, -1);
        long total = 0;
        for (int i = 0; i < nums.length; i++) {
            total = (total + nums[i]) % k;
            if (!firstSeen.containsKey(total)) {
                firstSeen.put(total, i);
            } else if (i - firstSeen.get(total) >= 2) {
                return true;
            }
        }
        return false;
    }
}
