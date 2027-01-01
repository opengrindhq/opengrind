class Solution {
    public long beautifulSubarrays(int[] nums) {
        Map<Integer, Long> seen = new HashMap<>(); // how many times each running XOR came up
        seen.put(0, 1L); // the empty start counts once
        int running = 0;
        long count = 0;
        for (int x : nums) {
            running ^= x;
            long found = seen.getOrDefault(running, 0L);
            count += found;
            seen.put(running, found + 1);
        }
        return count;
    }
}
