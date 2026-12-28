class Solution {
    public long countIntersections(int[] lines, int[][] rects) {
        int[] xs = lines.clone();
        Arrays.sort(xs);
        long total = 0;
        for (int[] r : rects) {
            // Lines on the left side are taken away, and lines on the right side are never counted.
            int upToLeft = countUpTo(xs, r[0]);
            int beforeRight = countBefore(xs, r[2]);
            int inside = beforeRight - upToLeft;
            total += 2L * inside;
        }
        return total;
    }

    // How many lines sit at side or left of it.
    private static int countUpTo(int[] xs, int side) {
        int lo = 0, hi = xs.length;
        while (lo < hi) {
            int mid = (lo + hi) >>> 1;
            if (xs[mid] <= side) lo = mid + 1; else hi = mid;
        }
        return lo;
    }

    // How many lines sit strictly left of side.
    private static int countBefore(int[] xs, int side) {
        int low = 0, high = xs.length;
        while (low < high) {
            int mid = (low + high) >>> 1;
            if (xs[mid] < side) low = mid + 1; else high = mid;
        }
        return low;
    }
}
