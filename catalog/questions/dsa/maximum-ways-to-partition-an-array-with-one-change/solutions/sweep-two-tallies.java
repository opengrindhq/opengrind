class Solution {
    public int waysToPartition(int[] nums, int k) {
        int n = nums.length;
        long total = 0;
        for (int x : nums) {
            total += x;
        }
        // before[p] is the sum of the first p elements.
        long[] before = new long[n + 1];
        for (int i = 0; i < n; i++) {
            before[i + 1] = before[i] + nums[i];
        }
        Map<Long, Integer> ahead = new HashMap<>();
        Map<Long, Integer> behind = new HashMap<>();
        for (int p = 1; p < n; p++) {
            ahead.merge(before[p], 1, Integer::sum);
        }
        int best = 0;
        for (int p = 1; p < n; p++) {
            if (2 * before[p] == total) {
                best++;
            }
        }
        for (int i = 0; i < n; i++) {
            if (i > 0) {
                ahead.merge(before[i], -1, Integer::sum);
                behind.merge(before[i], 1, Integer::sum);
            }
            long delta = k - nums[i];
            int ways = 0;
            long s = total + delta;
            if (s % 2 == 0) {
                ways += behind.getOrDefault(s / 2, 0);
            }
            long t = total - delta;
            if (t % 2 == 0) {
                ways += ahead.getOrDefault(t / 2, 0);
            }
            best = Math.max(best, ways);
        }
        return best;
    }
}
