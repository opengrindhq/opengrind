class Solution {
    public int addRungs(int[] rungs, int dist) {
        long added = 0;
        long height = 0;
        for (int rung : rungs) {
            long gap = rung - height;
            if (gap > dist) {
                // The top of the gap already has a rung, so count the full climbs that end below it.
                long need = (gap - 1) / dist;
                added += need;
            }
            height = rung;
        }
        return (int) added;
    }
}
