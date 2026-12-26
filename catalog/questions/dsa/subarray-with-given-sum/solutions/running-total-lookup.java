class Solution {
    public int[] subarrayWithGivenSum(int[] nums, long target) {
        // Each running total, with the position where a run right after it starts.
        Map<Long, Integer> firstStart = new HashMap<>();
        firstStart.put(0L, 0);
        long total = 0;
        for (int end = 0; end < nums.length; end++) {
            total += nums[end];
            long need = total - target;  // the total just before a run that ends here and adds up to target
            // Look up before storing this total, so the run found is never empty.
            if (firstStart.containsKey(need)) {
                int start = firstStart.get(need);
                return new int[]{start, end};
            }
            int after = end + 1;  // where a run right after this total starts
            firstStart.putIfAbsent(total, after);
        }
        return new int[]{-1, -1};
    }
}
