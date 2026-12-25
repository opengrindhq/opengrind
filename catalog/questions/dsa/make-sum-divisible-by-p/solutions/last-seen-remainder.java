class Solution {
    public int minSubarray(int[] nums, int p) {
        int n = nums.length;
        long total = 0; // up to 10^14, past 32 bits
        for (int x : nums) total += x;
        long extra = total % p; // how far the total is past a multiple of p
        if (extra == 0) return 0;
        // remainder -> the latest position a run can start at with that remainder before it
        Map<Long, Integer> lastSeen = new HashMap<>();
        lastSeen.put(0L, 0);
        long running = 0;
        int best = n;
        for (int j = 1; j <= n; j++) {
            int x = nums[j - 1];
            running = (running + x) % p;
            long wanted = (running - extra + p) % p; // + p keeps it from going negative
            int start = lastSeen.getOrDefault(wanted, -1);
            if (start >= 0) {
                int length = j - start;
                if (length < n) best = Math.min(best, length);
            }
            lastSeen.put(running, j);
        }
        return best < n ? best : -1;
    }
}
