class Solution {
    public long beautifulSubarrays(int[] nums) {
        Map<Integer, Long> seen = new HashMap<>();
        seen.put(0, 1L);
        int running = 0;
        long count = 0;
        for (int x : nums) {
            running ^= x;
            long before = seen.getOrDefault(running, 0L);
            count += before;
            seen.put(running, before + 1);
        }
        return count;
    }
}
