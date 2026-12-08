class Solution {
    public long maxRemainingSum(int[] arr, int k) {
        int keep = arr.length - k;
        long window = 0;
        for (int i = 0; i < keep; i++) window += arr[i];
        long best = window;
        for (int a = 1; a <= k; a++) {
            window += arr[a + keep - 1] - arr[a - 1];
            best = Math.max(best, window);
        }
        return best;
    }
}
