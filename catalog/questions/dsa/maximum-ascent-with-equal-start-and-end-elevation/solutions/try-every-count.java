class Solution {
    public int maxAscent(int days, int up, int down) {
        long best = 0;
        for (int ups = 0; ups <= days; ups++) {
            long total = (long) ups * up;
            long downs = total / down;
            long rest = total % down; // metres still above the start
            long used = ups + downs;
            if (rest == 0 && used <= days) best = Math.max(best, total);
        }
        return (int) best;
    }
}
