class Solution {
    public int minPaintTime(int painters, int[] boards, int unitTime) {
        long total = 0, lo = 0;
        for (int board : boards) {
            total += board;
            lo = Math.max(lo, board);
        }
        long hi = total;
        while (lo < hi) {
            long mid = lo + (hi - lo) / 2;
            int needed = paintersNeeded(boards, mid);
            if (needed <= painters) {
                hi = mid; // mid works, so every larger cap does too; mid may still be the smallest
            } else {
                lo = mid + 1; // mid needs too many painters, so every smaller cap does too
            }
        }
        return (int) (lo * unitTime % 10000003L);
    }

    private int paintersNeeded(int[] boards, long cap) {
        int count = 1;
        long load = 0;
        for (int board : boards) {
            if (load + board > cap) {
                count++;
                load = board;
            } else {
                load += board;
            }
        }
        return count;
    }
}
