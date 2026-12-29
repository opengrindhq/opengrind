class Solution {
    public long minimumOperations(int[] nums, int[] target) {
        int n = nums.length;
        long total = 0;
        long prev = 0; // before the first entry nothing has to move
        for (int i = 0; i <= n; i++) {
            // How far this entry must move. Past the last entry nothing has to move, so the need is zero again.
            long need = i < n ? (long) target[i] - nums[i] : 0;
            long change = Math.abs(need - prev);
            total += change;
            prev = need;
        }
        // One move takes at most two off the total, and there is always a move that takes two.
        return total / 2;
    }
}
