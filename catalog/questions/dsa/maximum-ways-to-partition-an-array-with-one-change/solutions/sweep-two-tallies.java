class Solution {
    public int waysToPartition(int[] nums, int k) {
        int n = nums.length;
        long total = 0;
        for (int x : nums) {
            total += x;
        }
        // before[p] is the sum of the first p elements.
        long[] before = new long[n + 1];
        for (int j = 0; j < n; j++) {
            before[j + 1] = before[j] + nums[j];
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
            long newTotal = total + delta;
            int foundBehind = 0;
            int foundAhead = 0;
            // Split points before element i keep their sums, so they need half of the new total as it is.
            if (newTotal % 2 == 0) {
                long needBehind = newTotal / 2;
                foundBehind = behind.getOrDefault(needBehind, 0);
            }
            // Split points after element i will move by delta. before + delta = (total + delta) / 2 gives this need.
            if ((total - delta) % 2 == 0) {
                long needAhead = (total - delta) / 2;
                foundAhead = ahead.getOrDefault(needAhead, 0);
            }
            int ways = foundBehind + foundAhead;
            best = Math.max(best, ways);
        }
        return best;
    }
}
