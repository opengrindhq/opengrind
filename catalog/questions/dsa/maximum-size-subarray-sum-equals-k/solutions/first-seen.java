class Solution {
    public int longestSubarrayWithSum(int[] nums, int k) {
        Map<Long, Integer> firstSeen = new HashMap<>();
        firstSeen.put(0L, -1);
        long total = 0;
        int best = 0;
        for (int i = 0; i < nums.length; i++) {
            total += nums[i];
            Integer j = firstSeen.get(total - k);
            if (j != null) best = Math.max(best, i - j);
            firstSeen.putIfAbsent(total, i);
        }
        return best;
    }
}
