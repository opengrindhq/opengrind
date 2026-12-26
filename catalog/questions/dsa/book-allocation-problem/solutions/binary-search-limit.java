class Solution {
    public int bookAllocation(int[] pages, int students) {
        if (students > pages.length) return -1;
        int lo = 0, total = 0;
        for (int p : pages) {
            lo = Math.max(lo, p);
            total += p;
        }
        int hi = total;
        while (lo < hi) {
            int mid = lo + (hi - lo) / 2;
            int needed = studentsNeeded(pages, mid);
            if (needed <= students) {
                hi = mid;
            } else {
                lo = mid + 1;
            }
        }
        return lo;
    }

    private int studentsNeeded(int[] pages, int limit) {
        int count = 1;
        int load = 0;
        for (int p : pages) {
            int grown = load + p;
            if (grown > limit) {
                count++;
                load = p;
            } else {
                load = grown;
            }
        }
        return count;
    }
}
