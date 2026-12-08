class Solution {
    public int minSubarray(int[] nums, int p) {
        long total = 0;
        for (int x : nums) total += x;
        long target = total % p;
        if (target == 0) return 0;
        int n = nums.length;
        Map<Long, Integer> lastSeen = new HashMap<>();
        lastSeen.put(0L, 0);
        long running = 0;
        int best = n;
        for (int j = 1; j <= n; j++) {
            running = (running + nums[j - 1]) % p;
            long wanted = ((running - target) % p + p) % p;
            Integer i = lastSeen.get(wanted);
            if (i != null && j - i < n) best = Math.min(best, j - i);
            lastSeen.put(running, j);
        }
        return best < n ? best : -1;
    }
}
