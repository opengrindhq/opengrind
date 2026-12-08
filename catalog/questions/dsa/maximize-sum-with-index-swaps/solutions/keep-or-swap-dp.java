class Solution {
    public long maxSum(int[] arr1, int[] arr2) {
        int n = arr1.length;
        long[] best = {Math.abs(arr1[0] - arr2[0]), Math.abs(arr1[0] - arr2[0])};
        for (int i = 1; i < n; i++) {
            long[] next = new long[2];
            for (int t = 0; t < 2; t++) {
                int top = t == 0 ? arr1[i] : arr2[i];
                int bottom = t == 0 ? arr2[i] : arr1[i];
                long fromKeep = best[0] + Math.abs(top - arr2[i - 1]);
                long fromSwap = best[1] + Math.abs(top - arr1[i - 1]);
                next[t] = Math.max(fromKeep, fromSwap) + Math.abs(top - bottom);
            }
            best = next;
        }
        return Math.max(best[0], best[1]);
    }
}
