class Solution {
    public int[] maxGcdAfterReplace(int[][] arrays, int[] bounds) {
        int[] answers = new int[arrays.length];
        for (int t = 0; t < arrays.length; t++) {
            int[] a = arrays[t];
            int m = bounds[t];
            int n = a.length;
            if (n == 1) {
                answers[t] = Math.max(a[0], m);
                continue;
            }
            int whole = 0, hi = 0;
            for (int x : a) {
                whole = gcd(whole, x);
                hi = Math.max(hi, x);
            }
            int top = Math.min(m, hi);
            int need = n - 1;
            int best = whole;
            int[] left = new int[n];
            for (int d = top; d > whole; d--) {
                int hits = 0;
                for (int i = 0; i < n; i++) {
                    left[i] = a[i] % d;
                    if (left[i] == 0) hits++;
                }
                if (hits >= need) {
                    best = d;
                    break;
                }
            }
            answers[t] = best;
        }
        return answers;
    }

    private int gcd(int x, int y) {
        while (y != 0) {
            int r = x % y;
            x = y;
            y = r;
        }
        return x;
    }
}
