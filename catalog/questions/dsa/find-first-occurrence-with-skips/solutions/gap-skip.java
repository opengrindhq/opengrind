class Solution {
    public int findFirst(int[] heights, int k, int h) {
        int n = heights.length;
        int i = 0;
        while (i < n) {
            long gap = Math.abs((long) heights[i] - h);
            if (gap == 0) return i;
            // Reaching h takes at least ceil(gap / k) steps, so the positions in between can't hold it.
            i += (int) ((gap + k - 1) / k);
        }
        return -1;
    }
}
