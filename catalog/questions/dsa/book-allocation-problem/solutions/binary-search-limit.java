class Solution {
    public int bookAllocation(int[] pages, int students) {
        if (students > pages.length) return -1;
        int lo = 0, hi = 0;
        for (int p : pages) {
            lo = Math.max(lo, p);
            hi += p;
        }
        while (lo < hi) {
            int mid = lo + (hi - lo) / 2;
            if (studentsNeeded(pages, mid) <= students) {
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
            if (load + p > limit) {
                count++;
                load = p;
            } else {
                load += p;
            }
        }
        return count;
    }
}
