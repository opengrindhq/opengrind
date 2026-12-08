class Solution {
    public double[] sampleStats(int[] count) {
        long total = 0, weighted = 0;
        int lo = -1, hi = -1, mode = 0;
        for (int v = 0; v < count.length; v++) {
            total += count[v];
            weighted += (long) v * count[v];
            if (count[v] > 0) {
                if (lo < 0) lo = v;
                hi = v;
            }
            if (count[v] > count[mode]) mode = v;
        }
        double median;
        if (total % 2 == 1) {
            median = valueAt(count, total / 2);
        } else {
            median = (valueAt(count, total / 2 - 1) + valueAt(count, total / 2)) / 2.0;
        }
        return new double[] {lo, hi, (double) weighted / total, median, mode};
    }

    private static int valueAt(int[] count, long position) {
        long seen = 0;
        for (int v = 0; v < count.length; v++) {
            seen += count[v];
            if (seen > position) return v;
        }
        return -1;
    }
}
