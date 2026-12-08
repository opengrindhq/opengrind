class Solution {
    public int[] maxOfMins(int[] arr) {
        int n = arr.length;
        long none = -1000000000000000000L;
        int[] left = new int[n];
        int[] right = new int[n];
        Arrays.fill(left, -1);
        Arrays.fill(right, n);
        int[] open = new int[n];
        int top = 0;
        for (int i = 0; i < n; i++) {
            while (top > 0 && arr[open[top - 1]] >= arr[i]) {
                right[open[--top]] = i;
            }
            left[i] = top > 0 ? open[top - 1] : -1;
            open[top++] = i;
        }
        long[] best = new long[n + 2];
        Arrays.fill(best, none);
        for (int i = 0; i < n; i++) {
            int span = right[i] - left[i] - 1;
            best[span] = Math.max(best[span], arr[i]);
        }
        for (int k = n - 1; k >= 1; k--) best[k] = Math.max(best[k], best[k + 1]);
        int[] out = new int[n];
        for (int k = 1; k <= n; k++) out[k - 1] = (int) best[k];
        return out;
    }
}
