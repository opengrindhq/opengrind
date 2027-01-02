class Solution {
    public int maxEqualLength(int[] a, int x) {
        int best = 0;
        for (int left = 0; left < a.length; left++) {
            long high = 0, total = 0;
            int size = 0;  // the longest run from this start that fits the budget
            for (int right = left; right < a.length; right++) {
                high = Math.max(high, a[right]);
                total += a[right];
                long cost = (right - left + 1) * high - total;
                if (cost > x) break;  // a longer run never costs less
                size = right - left + 1;
            }
            best = Math.max(best, size);
        }
        return best;
    }
}
