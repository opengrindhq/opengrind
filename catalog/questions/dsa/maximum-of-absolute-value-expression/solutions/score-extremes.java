class Solution {
    public int maxAbsValExpr(int[] arr1, int[] arr2) {
        int n = arr1.length;
        int[] signs = {1, -1};
        long best = 0;
        for (int s1 : signs) {
            for (int s2 : signs) {
                long high = Long.MIN_VALUE;
                long low = Long.MAX_VALUE;
                for (int i = 0; i < n; i++) {
                    long score = (long) s1 * arr1[i] + (long) s2 * arr2[i] + i;
                    high = Math.max(high, score);
                    low = Math.min(low, score);
                }
                best = Math.max(best, high - low);
            }
        }
        return (int) best;
    }
}
