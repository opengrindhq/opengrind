class Solution {
    public int divideChocolates(int[] arr, int k) {
        int need = k + 1;
        int lo = Integer.MAX_VALUE, hi = 0;
        for (int x : arr) {
            lo = Math.min(lo, x);
            hi += x;
        }
        int best = 0;
        for (int target = lo; target <= hi; target++) {
            int made = countPieces(arr, target);
            if (made < need) break;
            best = target;
        }
        return best;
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
