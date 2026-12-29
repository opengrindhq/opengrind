import java.util.Arrays;

class Solution {
    public int maximizeWin(int[] prizePositions, int k) {
        int[] xs = prizePositions;  // sorted
        int[] starts = Arrays.stream(xs).distinct().toArray();
        int best = 0;
        for (int a : starts) {
            for (int b : starts) {
                int first = count(xs, a, a + k);  // at most 2 * 10^9, which fits in an int
                int second = count(xs, b, b + k);
                // The windows share the positions from the later start to the earlier end.
                int shared = count(xs, Math.max(a, b), Math.min(a, b) + k);
                int total = first + second - shared;
                best = Math.max(best, total);
            }
        }
        return best;
    }

    // Prizes at positions lo through hi. None when lo is past hi.
    private int count(int[] xs, int lo, int hi) {
        if (lo > hi) return 0;
        return firstAtLeast(xs, hi + 1) - firstAtLeast(xs, lo);
    }

    // First index whose position is at least the limit.
    private int firstAtLeast(int[] xs, int limit) {
        int lo = 0, hi = xs.length;
        while (lo < hi) {
            int mid = (lo + hi) >>> 1;
            if (xs[mid] < limit) lo = mid + 1;
            else hi = mid;
        }
        return lo;
    }
}
