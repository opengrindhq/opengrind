class Solution {
    public int maxAfterRangeIncrements(int n, int[][] operations) {
        int[] diff = new int[n + 2];
        for (int[] op : operations) {
            diff[op[0]]++;
            diff[op[1] + 1]--;
        }
        int best = 0, cur = 0;
        for (int i = 1; i <= n; i++) {
            cur += diff[i];
            best = Math.max(best, cur);
        }
        return best;
    }
}
