class Solution {
    public int countSubsets(int[] values, int low, int high) {
        int half = values.length / 2;
        long[] left = sums(values, 0, half);
        long[] right = sums(values, half, values.length);
        Arrays.sort(right);
        long total = 0;
        for (long s : left) {
            total += upperBound(right, high - s) - lowerBound(right, low - s);
        }
        return (int) total;
    }

    private long[] sums(int[] values, int from, int to) {
        long[] out = new long[1 << (to - from)];
        int size = 1;
        for (int i = from; i < to; i++) {
            for (int j = 0; j < size; j++) out[size + j] = out[j] + values[i];
            size *= 2;
        }
        return out;
    }

    private int lowerBound(long[] a, long x) {
        int lo = 0, hi = a.length;
        while (lo < hi) {
            int mid = (lo + hi) >>> 1;
            if (a[mid] < x) lo = mid + 1; else hi = mid;
        }
        return lo;
    }

    private int upperBound(long[] a, long x) {
        int lo = 0, hi = a.length;
        while (lo < hi) {
            int mid = (lo + hi) >>> 1;
            if (a[mid] <= x) lo = mid + 1; else hi = mid;
        }
        return lo;
    }
}
