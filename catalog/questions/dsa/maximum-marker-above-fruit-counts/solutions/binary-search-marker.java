class Solution {
    public int maxMarker(int[] counts, long target) {
        int lo = 0, hi = 0;
        for (int c : counts) hi = Math.max(hi, c);
        while (lo < hi) {
            int mid = lo + (hi - lo + 1) / 2;
            long taken = 0;
            for (int c : counts)
                if (c > mid) taken += c - mid;
            if (taken >= target) lo = mid;
            else hi = mid - 1;
        }
        return lo;
    }
}
