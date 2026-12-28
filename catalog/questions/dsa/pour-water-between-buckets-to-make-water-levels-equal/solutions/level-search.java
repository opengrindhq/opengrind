class Solution {
    public double maxEqualLevel(int[] buckets, int loss) {
        int[] b = buckets.clone();
        Arrays.sort(b);
        int n = b.length;
        long[] prefix = new long[n + 1];
        for (int i = 0; i < n; i++) prefix[i + 1] = prefix[i] + b[i];
        double keep = (100 - loss) / 100.0;
        double lo = 0, hi = b[n - 1];
        for (int iter = 0; iter < 100; iter++) {
            double mid = (lo + hi) / 2;
            int below = countBelow(b, mid);
            int above = countUpTo(b, mid);
            int higher = n - above;
            long lowWater = prefix[below];
            long highWater = prefix[n] - prefix[above];
            double deficit = below * mid - lowWater;
            double surplus = highWater - higher * mid;
            double arrives = surplus * keep; // the rest leaks on the way
            if (arrives >= deficit) lo = mid; else hi = mid;
        }
        return lo;
    }

    private int countBelow(int[] b, double x) {
        int lo = 0, hi = b.length;
        while (lo < hi) {
            int m = (lo + hi) >>> 1;
            if (b[m] < x) lo = m + 1; else hi = m;
        }
        return lo;
    }

    private int countUpTo(int[] b, double x) {
        int lo = 0, hi = b.length;
        while (lo < hi) {
            int m = (lo + hi) >>> 1;
            if (b[m] <= x) lo = m + 1; else hi = m;
        }
        return lo;
    }
}
