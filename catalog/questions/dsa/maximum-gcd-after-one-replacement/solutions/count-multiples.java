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
            int[] freq = new int[hi + 1];
            for (int x : a) freq[x]++;
            int best = whole;
            for (int d = Math.min(m, hi); d > best; d--) {
                int hits = 0;
                for (int k = d; k <= hi; k += d) hits += freq[k];
                if (hits >= n - 1) {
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
