class Solution {
    public int divideChocolates(int[] arr, int k) {
        int need = k + 1;
        int lo = Integer.MAX_VALUE, hi = 0;
        for (int x : arr) {
            lo = Math.min(lo, x);
            hi += x;
        }
        while (lo < hi) {
            int mid = lo + (hi - lo + 1) / 2;
            int made = countPieces(arr, mid);
            if (made >= need) lo = mid;
            else hi = mid - 1;
        }
        return lo;
    }

    private int countPieces(int[] arr, int target) {
        int pieces = 0, run = 0;
        for (int x : arr) {
            int grown = run + x;
            if (grown >= target) {
                pieces++;
                run = 0;
            } else {
                run = grown;
            }
        }
        return pieces;
    }
}
