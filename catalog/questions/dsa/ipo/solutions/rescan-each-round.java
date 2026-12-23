class Solution {
    public int findMaximizedCapital(int k, int w, int[] profits, int[] capital) {
        int n = profits.length;
        boolean[] done = new boolean[n];
        long cash = w;
        for (int round = 0; round < k; round++) {
            int best = -1;  // position of the most profitable project the cash covers
            for (int i = 0; i < n; i++) {
                if (!done[i] && capital[i] <= cash && (best == -1 || profits[i] > profits[best])) best = i;
            }
            if (best == -1) break;
            done[best] = true;
            cash += profits[best];
        }
        return (int) cash;
    }
}
