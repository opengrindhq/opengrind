import java.util.Arrays;

class Solution {
    public int minWastedSpace(int[] packages, int[][] boxes) {
        final long MOD = 1_000_000_007L;
        int[] sorted = packages.clone();
        Arrays.sort(sorted);
        int n = sorted.length;
        long[] prefix = new long[n + 1];
        for (int i = 0; i < n; i++) prefix[i + 1] = prefix[i] + sorted[i];
        boolean found = false;
        long best = 0;
        for (int[] box : boxes) {
            int[] sizes = box.clone();
            Arrays.sort(sizes);
            if (sizes[sizes.length - 1] < sorted[n - 1]) continue;  // the largest package doesn't fit this supplier
            long waste = 0;
            int start = 0;  // packages before this index are already placed
            for (int b : sizes) {
                // Packages larger than the previous box and at most b use the box b, the smallest that fits them.
                int end = firstGreater(sorted, b);
                waste += (long) b * (end - start) - (prefix[end] - prefix[start]);
                start = end;
            }
            best = found ? Math.min(best, waste) : waste;
            found = true;
        }
        if (!found) return -1;
        return (int) (best % MOD);
    }

    // Index of the first value greater than b in a sorted array.
    private int firstGreater(int[] sorted, int b) {
        int lo = 0, hi = sorted.length;
        while (lo < hi) {
            int mid = (lo + hi) / 2;
            if (sorted[mid] <= b) {
                lo = mid + 1;
            } else {
                hi = mid;
            }
        }
        return lo;
    }
}
