class Solution {
    public int maxFrequency(int[] nums, int k, int numOperations) {
        // Each number, and the lowest and highest value it can be moved to.
        Set<Long> targets = new HashSet<>();
        for (int v : nums) {
            targets.add((long) v - k);
            targets.add((long) v);
            targets.add((long) v + k);
        }

        int best = 0;
        for (long target : targets) {
            int same = 0, reachable = 0;
            for (int v : nums) {
                long gap = Math.abs(v - target);
                if (gap == 0) same++;
                if (gap <= k) reachable++;
            }
            int moved = Math.min(numOperations, reachable - same);
            int total = same + moved;
            best = Math.max(best, total);
        }
        return best;
    }
}
