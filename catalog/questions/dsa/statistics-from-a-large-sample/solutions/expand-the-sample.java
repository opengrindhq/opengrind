import java.util.ArrayList;
import java.util.Collections;
import java.util.List;

class Solution {
    public double[] sampleStats(int[] count) {
        List<Integer> present = new ArrayList<>();  // the values in the sample
        for (int v = 0; v < count.length; v++) {
            if (count[v] > 0) present.add(v);
        }
        List<Integer> xs = new ArrayList<>();
        for (int v : present) {
            int copies = count[v];
            for (int i = 0; i < copies; i++) xs.add(v);
        }
        Collections.sort(xs);
        int n = xs.size();
        double median;
        if (n % 2 == 1) {
            median = xs.get(n / 2);
        } else {
            int low = xs.get(n / 2 - 1), high = xs.get(n / 2);
            median = (low + high) / 2.0;
        }
        long sum = 0;
        for (int x : xs) sum += x;
        double mean = (double) sum / n;
        int mode = present.get(0);
        for (int v : present) {
            if (count[v] > count[mode]) mode = v;
        }
        return new double[] {xs.get(0), xs.get(n - 1), mean, median, mode};
    }
}
