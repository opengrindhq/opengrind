class Solution {
    public long minTotalDistance(int n, int[] gates, int[] fishermen) {
        int[][] orders = {{0, 1, 2}, {0, 2, 1}, {1, 0, 2}, {1, 2, 0}, {2, 0, 1}, {2, 1, 0}};
        long best = -1;
        for (int[] order : orders) {
            int[] free = new int[n];
            for (int i = 0; i < n; i++) free[i] = i + 1;
            int size = n;
            long total = 0;
            for (int idx : order) {
                int g = gates[idx], k = fishermen[idx];
                int hi = lowerBound(free, size, g);
                int lo = hi - 1;
                for (int s = 0; s < k; s++) {
                    if (lo >= 0 && (hi >= size || g - free[lo] <= free[hi] - g)) {
                        total += g - free[lo];
                        lo--;
                    } else {
                        total += free[hi] - g;
                        hi++;
                    }
                }
                int removed = hi - (lo + 1);
                System.arraycopy(free, hi, free, lo + 1, size - hi);
                size -= removed;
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
