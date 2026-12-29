import java.util.Arrays;

class Solution {
    public long minTotalDistance(int n, int[] gates, int[] fishermen) {
        int[][] orders = {{0, 1, 2}, {0, 2, 1}, {1, 0, 2}, {1, 2, 0}, {2, 0, 1}, {2, 1, 0}};
        long best = -1;
        for (int[] order : orders) {
            int[] free = new int[n];
            for (int spot = 1; spot <= n; spot++) free[spot - 1] = spot;
            int size = n;
            int[][] taken = new int[3][];
            for (int i : order) {
                int g = gates[i];
                int hi = lowerBound(free, size, g);
                int lo = hi - 1;
                for (int person = 0; person < fishermen[i]; person++) {
                    // The nearer of the two wins. A tie, or nothing left above, goes to the lower spot.
                    if (lo >= 0 && (hi >= size || g - free[lo] <= free[hi] - g)) lo--;
                    else hi++;
                }
                // The group filled one unbroken stretch of the free list: copy it, then close the gap.
                taken[i] = Arrays.copyOfRange(free, lo + 1, hi);
                System.arraycopy(free, hi, free, lo + 1, size - hi);
                size -= taken[i].length;
            }
            long total = 0;
            for (int i = 0; i < 3; i++) {
                for (int spot : taken[i]) total += Math.abs(spot - gates[i]);
            }
            if (best < 0 || total < best) best = total;
        }
        return best;
    }

    private int lowerBound(int[] a, int size, int key) {
        int lo = 0, hi = size;
        while (lo < hi) {
            int mid = (lo + hi) >>> 1;
            if (a[mid] < key) lo = mid + 1; else hi = mid;
        }
        return lo;
    }
}
