class Solution {
    public int[] kthSmallestPrimeFraction(int[] arr, int k) {
        double lo = 0.0, hi = 1.0;
        for (int round = 0; round < 100; round++) {
            double mid = (lo + hi) / 2;
            if (scan(arr, mid)[0] >= k) hi = mid; else lo = mid;
        }
        int[] s = scan(arr, hi);
        return new int[]{s[1], s[2]};
    }

    // Returns {count, numerator, denominator} for the fractions at most x; numerator 0 means none.
    private int[] scan(int[] arr, double x) {
        int n = arr.length;
        int count = 0, bp = 0, bq = 1;
        int j = 1;
        for (int i = 0; i < n - 1; i++) {
            j = Math.max(j, i + 1);
            // A larger denominator makes the fraction smaller, so move j right until it is at most x.
            while (j < n && arr[i] > x * arr[j]) j++;
            count += n - j;
            if (j < n && (bp == 0 || (long) arr[i] * bq > (long) bp * arr[j])) {
                bp = arr[i];
                bq = arr[j];
            }
        }
        return new int[]{count, bp, bq};
    }
}
