import java.util.ArrayList;
import java.util.List;

class Solution {
    public double[] sampleStats(int[] count) {
        List<Integer> present = new ArrayList<>();  // the values in the sample, smallest first
        for (int v = 0; v < count.length; v++) {
            if (count[v] > 0) present.add(v);
        }
        int minimum = present.get(0), maximum = present.get(present.size() - 1);
        long total = 0, weighted = 0;
        int mode = minimum;
        for (int v : present) {
            int copies = count[v];
            long part = (long) v * copies;
            total += copies;
            weighted += part;
            if (copies > count[mode]) mode = v;
        }
        double median;
        if (total % 2 == 1) {
            median = valueAt(count, present, total / 2);
        } else {
            int low = valueAt(count, present, total / 2 - 1);
            int high = valueAt(count, present, total / 2);
            median = (low + high) / 2.0;
        }
        return new double[] {minimum, maximum, (double) weighted / total, median, mode};
    }

    // The value at this 0-based place in the sorted sample: walk the counts until they pass it.
    private static int valueAt(int[] count, List<Integer> present, long place) {
        long seen = 0;
        for (int v : present) {
            int copies = count[v];
            seen += copies;
            if (seen > place) return v;
        }
        return -1;
    }
}
