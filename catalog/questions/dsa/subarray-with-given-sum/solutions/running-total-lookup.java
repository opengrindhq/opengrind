class Solution {
    public int[] subarrayWithGivenSum(int[] nums, long target) {
        // Maps a running total to the first position where it appears; position k means the first k values.
        Map<Long, Integer> firstSeen = new HashMap<>();
        firstSeen.put(0L, 0);
        long total = 0;
        for (int end = 0; end < nums.length; end++) {
            total += nums[end];
            // Look up before storing this total, so the run found is never empty.
            Integer start = firstSeen.get(total - target);
            if (start != null) {
                return new int[]{start, end};
            }
            firstSeen.putIfAbsent(total, end + 1);
        }
        return new int[]{-1, -1};
    }
}
