class Solution {
    public long[] transformAfterK(int[] arr, int k) {
        long[] res = new long[arr.length];
        long mx = Long.MIN_VALUE, mn = Long.MAX_VALUE;
        for (int x : arr) {
            mx = Math.max(mx, x);
            mn = Math.min(mn, x);
        }
        for (int i = 0; i < arr.length; i++) {
            if (k == 0) res[i] = arr[i];
            else if (k % 2 == 1) res[i] = mx - arr[i];
            else res[i] = arr[i] - mn;
        }
        return res;
    }
}
