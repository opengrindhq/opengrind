import java.util.*;

class Solution {
    public long makeSimilar(int[] nums, int[] target) {
        long total = 0;
        for (int parity = 0; parity < 2; parity++) {
            int[] a = keep(nums, parity);
            int[] b = keep(target, parity);
            Arrays.sort(a);
            Arrays.sort(b);
            for (int k = 0; k < a.length; k++) {
                total += Math.abs(a[k] - b[k]);
            }
        }
        return total / 4;
    }

    private static int[] keep(int[] values, int parity) {
        int count = 0;
        for (int v : values) {
            if (v % 2 == parity) count++;
        }
        int[] out = new int[count];
        int k = 0;
        for (int v : values) {
            if (v % 2 == parity) out[k++] = v;
        }
        return out;
    }
}
