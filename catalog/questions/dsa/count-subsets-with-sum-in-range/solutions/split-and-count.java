class Solution {
    public int countSubsets(int[] values, int low, int high) {
        int half = values.length / 2;
        long[] left = subsetSums(values, 0, half);
        long[] right = subsetSums(values, half, values.length);
        Arrays.sort(right);
        long total = 0;
        for (long s : left) {
            long least = low - s, most = high - s;
            int first = lowerBound(right, least);
            int past = upperBound(right, most);
            int matches = past - first;
            total += matches;
        }
        return (int) total;
    }

    private long[] subsetSums(int[] values, int from, int to) {
        long[] sums = new long[1 << (to - from)];
        int size = 1;
        for (int i = from; i < to; i++) {
            for (int j = 0; j < size; j++) sums[size + j] = sums[j] + values[i];
            size *= 2;
        }
        return sums;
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
