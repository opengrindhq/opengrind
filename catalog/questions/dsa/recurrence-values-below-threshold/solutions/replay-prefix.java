import java.util.*;

class Solution {
    public int[] recurrenceValuesBelowThreshold(int[] a, int b, int k, int m) {
        int[] out = new int[a.length];
        int count = 0;
        for (int i = 0; i < a.length; i++) {
            long running = 0;  // start over for every position
            for (int j = 0; j <= i; j++) {
                long total = a[j] * running + b;
                running = total % m;
            }
            if (running <= k) {
                out[count++] = (int) running;
            }
        }
        return Arrays.copyOf(out, count);
    }
}
