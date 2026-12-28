class Solution {
    public long numberOfWeeks(int[] milestones) {
        long total = 0;
        long largest = 0;
        for (int i = 0; i < milestones.length; i++) {
            int count = milestones[i];
            total += count;
            largest = Math.max(largest, count);
        }
        long rest = total - largest;
        // Two weeks on the largest project need a week on another one between them,
        // so it gets at most rest + 1 weeks, next to the rest weeks of the others.
        long mostApart = 2 * rest + 1;
        return Math.min(total, mostApart);
    }
}
