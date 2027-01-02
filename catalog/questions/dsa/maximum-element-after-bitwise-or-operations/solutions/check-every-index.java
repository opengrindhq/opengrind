class Solution {
    public int maxAfterOr(int[] a) {
        int best = 0;
        for (int i = 0; i < a.length; i++) {
            int reach = 0;
            for (int j = i % 2; j <= i; j += 2) {
                reach |= a[j];
            }
            best = Math.max(best, reach);
        }
        return best;
    }
}
