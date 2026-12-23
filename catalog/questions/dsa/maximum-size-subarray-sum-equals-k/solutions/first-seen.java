class Solution {
    public int longestSubarrayWithSum(int[] nums, int k) {
        Map<Long, Integer> first = new HashMap<>();  // each running total, with the first position it appeared at
        first.put(0L, -1);
        long total = 0;
        int best = 0;
        for (int i = 0; i < nums.length; i++) {
            total += nums[i];
            long need = total - k;  // the total just before a run that ends here and sums to k
            int before = first.getOrDefault(need, i);  // not seen: i itself, so the length is 0
            int length = i - before;
            best = Math.max(best, length);
            first.putIfAbsent(total, i);  // keep the first position, never a later one
        }
        return best;
    }
}
