class Solution {
    public int minPaintTime(int painters, int[] boards, int unitTime) {
        long lo = 0, hi = 0;
        for (int c : boards) {
            lo = Math.max(lo, c);
            hi += c;
        }
        while (lo < hi) {
            long mid = lo + (hi - lo) / 2;
            if (needed(boards, mid) <= painters) {
                hi = mid;
            } else {
                lo = mid + 1;
            }
        }
        return (int)((lo * (long) unitTime) % 10000003L);
    }

    private long needed(int[] boards, long cap) {
        long count = 1, load = 0;
        for (int c : boards) {
            if (load + c > cap) {
                count++;
                load = c;
            } else {
                load += c;
            }
        }
        return count;
    }
}
