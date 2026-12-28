class Solution {
    public long maxRemainingSum(int[] arr, int k) {
        int n = arr.length;
        // Whatever is removed, the elements that stay form one block of this length.
        int keep = n - k;
        long window = 0;
        for (int i = 0; i < keep; i++) window += arr[i];
        long best = window;
        for (int start = 1; start <= k; start++) {
            // The block moves one place right, to cover start..end.
            int end = start + keep - 1;
            int entering = arr[end];
            int leaving = arr[start - 1];
            window += entering - leaving;
            best = Math.max(best, window);
        }
        return best;
    }
}
