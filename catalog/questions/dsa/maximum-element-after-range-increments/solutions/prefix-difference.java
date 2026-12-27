class Solution {
    public int maxAfterRangeIncrements(int n, int[][] operations) {
        int[] diff = new int[n + 2];
        for (int[] op : operations) {
            int l = op[0], past = op[1] + 1;
            diff[l] += 1;
            diff[past] -= 1;
        }
        int best = 0, total = 0;
        for (int i = 1; i <= n; i++) {
            total += diff[i];
            best = Math.max(best, total);
        }
        return best;
    }
}
