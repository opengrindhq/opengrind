class Solution {
    public int addRungs(int[] rungs, int dist) {
        long added = 0;
        long height = 0;
        for (int rung : rungs) {
            long gap = rung - height;
            if (gap > dist) added += (gap - 1) / dist;
            height = rung;
        }
        return (int) added;
    }
}
