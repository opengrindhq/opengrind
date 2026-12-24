import java.util.*;

class Solution {
    public int[] kthSmallestPrimeFraction(int[] arr, int k) {
        int n = arr.length;
        List<int[]> ordered = new ArrayList<>();
        for (int i = 0; i < n; i++) {
            int top = arr[i];
            for (int j = i + 1; j < n; j++) {
                int bottom = arr[j];
                ordered.add(new int[]{top, bottom});
            }
        }
        // Cross-multiplying compares two fractions without dividing.
        ordered.sort((a, b) -> Long.compare((long) a[0] * b[1], (long) b[0] * a[1]));
        int position = k - 1;  // places are counted from 1, positions from 0
        return ordered.get(position);
    }
}
