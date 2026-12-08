class Solution {
    public int divideChocolates(int[] arr, int k) {
        int lo = Integer.MAX_VALUE, hi = 0;
        for (int x : arr) {
            lo = Math.min(lo, x);
            hi += x;
        }
        while (lo < hi) {
            int mid = lo + (hi - lo + 1) / 2;
            if (enough(arr, k, mid)) lo = mid;
            else hi = mid - 1;
        }
        return lo;
    }

    private boolean enough(int[] arr, int k, int target) {
        int pieces = 0, run = 0;
        for (int x : arr) {
            run += x;
            if (run >= target) {
                pieces++;
                run = 0;
            }
        }
        return pieces >= k + 1;
    }
}
