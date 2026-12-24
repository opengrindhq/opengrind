class Solution {
    public int[] kthSmallestPrimeFraction(int[] arr, int k) {
        double lo = 0.0, hi = 1.0;
        for (int round = 0; round < 100; round++) {
            double mid = (lo + hi) / 2;
            if (countAtMost(arr, mid)[0] >= k) hi = mid;  // the answer is at most mid
            else lo = mid;                                // the answer is above mid
        }
        int[] last = countAtMost(arr, hi);
        return new int[]{last[1], last[2]};
    }

    // Returns {count, bestTop, bestBottom} for the fractions at most x. bestTop is 0 when there is none.
    private int[] countAtMost(int[] arr, double x) {
        int n = arr.length;
        int count = 0, bestTop = 0, bestBottom = 1;
        int j = 1;  // never moves back: a bigger top needs a bigger bottom
        for (int i = 0; i < n - 1; i++) {
            j = Math.max(j, i + 1);
            // A larger bottom makes the fraction smaller, so move j right until it is at most x.
            while (j < n && arr[i] > x * arr[j]) j++;
            count += n - j;
            if (j < n && (bestTop == 0 || (long) arr[i] * bestBottom > (long) bestTop * arr[j])) {
                bestTop = arr[i];
                bestBottom = arr[j];
            }
        }
        return new int[]{count, bestTop, bestBottom};
    }
}
