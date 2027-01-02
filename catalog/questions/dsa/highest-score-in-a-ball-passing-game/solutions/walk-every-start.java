class Solution {
    public long getMaxFunctionValue(int[] receiver, long k) {
        long best = 0;
        for (int start = 0; start < receiver.length; start++) {
            int player = start;
            long total = start;  // the starting player holds the ball first
            for (long step = 1; step <= k; step++) {
                int passer = player;
                player = receiver[passer];
                total += player;
            }
            best = Math.max(best, total);
        }
        return best;
    }
}
