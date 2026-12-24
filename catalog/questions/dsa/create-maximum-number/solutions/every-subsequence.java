class Solution {
    public int[] maxNumber(int[] nums1, int[] nums2, int k) {
        int[][] best = {new int[0]};
        for (int take1 = 0; take1 <= Math.min(nums1.length, k); take1++) {
            int take2 = k - take1;
            if (take2 > nums2.length) continue;
            int[] pick1 = new int[take1];
            int[] pick2 = new int[take2];
            combinations(nums1, 0, pick1, 0, () -> combinations(nums2, 0, pick2, 0, () -> {
                int[] candidate = mergeDigits(pick1, pick2);
                if (compareLists(candidate, best[0]) > 0) best[0] = candidate;
            }));
        }
        return best[0];
    }

    // Runs use once for every way to fill the pick with digits in order.
    static void combinations(int[] digits, int start, int[] pick, int filled, Runnable use) {
        if (filled == pick.length) {
            use.run();
            return;
        }
        for (int at = start; at < digits.length; at++) {
            pick[filled] = digits[at];
            combinations(digits, at + 1, pick, filled + 1, use);
        }
    }

    static int[] mergeDigits(int[] a, int[] b) {
        int[] out = new int[a.length + b.length];
        int i = 0, j = 0, o = 0;
        while (i < a.length || j < b.length) {
            if (compareTails(a, i, b, j) > 0) out[o++] = a[i++];
            else out[o++] = b[j++];
        }
        return out;
    }

    static int compareTails(int[] a, int i, int[] b, int j) {
        while (i < a.length && j < b.length) {
            if (a[i] != b[j]) return Integer.compare(a[i], b[j]);
            i++;
            j++;
        }
        // The tail that still has digits left is the bigger one.
        return Integer.compare(a.length - i, b.length - j);
    }

    static int compareLists(int[] x, int[] y) {
        for (int t = 0; t < Math.min(x.length, y.length); t++) {
            if (x[t] != y[t]) return Integer.compare(x[t], y[t]);
        }
        return Integer.compare(x.length, y.length);
    }
}
