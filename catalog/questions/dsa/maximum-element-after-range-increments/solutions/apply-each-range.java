class Solution {
    public int maxAfterRangeIncrements(int n, int[][] operations) {
        int[] arr = new int[n + 1];
        for (int[] op : operations) {
            int l = op[0], r = op[1];
            for (int i = l; i <= r; i++) {
                arr[i] += 1;
            }
        }
        int best = 0;
        for (int i = 1; i <= n; i++) {
            best = Math.max(best, arr[i]);
        }
        return best;
    }
}
