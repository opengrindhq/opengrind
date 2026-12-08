class Solution {
    public long numberOfWeeks(int[] milestones) {
        long total = 0, largest = 0;
        for (int x : milestones) {
            total += x;
            largest = Math.max(largest, x);
        }
        long rest = total - largest;
        return Math.min(total, 2 * rest + 1);
    }
}
