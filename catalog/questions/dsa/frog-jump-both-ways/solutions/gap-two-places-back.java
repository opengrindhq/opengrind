class Solution {
    public int maxJump(int[] stones) {
        // Start from the first gap (all there is for two stones), then take every gap between stones two places apart.
        int best = stones[1] - stones[0];
        for (int i = 2; i < stones.length; i++) {
            best = Math.max(best, stones[i] - stones[i - 2]);
        }
        return best;
    }
}
