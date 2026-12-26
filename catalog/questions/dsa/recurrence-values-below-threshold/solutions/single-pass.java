import java.util.*;

class Solution {
    public int[] recurrenceValuesBelowThreshold(int[] a, int b, int k, int m) {
        int[] out = new int[a.length];
        int count = 0;
        long running = 0;
        for (int x : a) {
            long total = x * running + b;  // can pass 10 billion, so 64 bits
            running = total % m;
            if (running <= k) {
                out[count++] = (int) running;
            }
        }
        return Arrays.copyOf(out, count);
    }
}
