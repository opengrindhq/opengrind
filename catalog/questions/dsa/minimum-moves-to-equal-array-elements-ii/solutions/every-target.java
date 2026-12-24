class Solution {
    public long minMoves2(int[] nums) {
        long best = Long.MAX_VALUE;
        // One of the numbers in the list is always a best target, so try each one.
        for (long target : nums) {
            long total = 0;
            for (int x : nums) {
                long walk = Math.abs(x - target);
                total += walk;
            }
            best = Math.min(best, total);
        }
        return best;
    }
}
