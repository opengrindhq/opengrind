class Solution {
    public int[] kthSmallestPrimeFraction(int[] arr, int k) {
        double lo = 0.0, hi = 1.0;
        int[] s = {0, 0, 1};
        while (s[0] != k) {
            double mid = (lo + hi) / 2;
            s = countAtMost(arr, mid);
            if (s[0] > k) hi = mid;  // the answer is at most mid
            else if (s[0] < k) lo = mid;  // the answer is above mid
        }
        // Exactly k fractions are at most mid, so the largest of them is number k.
        return new int[]{s[1], s[2]};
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
