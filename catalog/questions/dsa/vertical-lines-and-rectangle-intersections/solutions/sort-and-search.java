class Solution {
    public long countIntersections(int[] lines, int[][] rects) {
        int[] xs = lines.clone();
        Arrays.sort(xs);
        long total = 0;
        for (int[] r : rects) {
            int inside = lowerBound(xs, r[2]) - upperBound(xs, r[0]);
            total += 2L * inside;
        }
        return total;
    }

    private static int lowerBound(int[] a, int v) {
        int lo = 0, hi = a.length;
        while (lo < hi) {
            int mid = (lo + hi) >>> 1;
            if (a[mid] < v) lo = mid + 1; else hi = mid;
        }
        return lo;
    }

    private static int upperBound(int[] a, int v) {
        int lo = 0, hi = a.length;
        while (lo < hi) {
            int mid = (lo + hi) >>> 1;
            if (a[mid] <= v) lo = mid + 1; else hi = mid;
        }
        return lo;
    }
}
