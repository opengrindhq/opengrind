class Solution {
    public int findFirst(int[] heights, int k, int h) {
        int n = heights.length;
        for (int i = 0; i < n; i++) {
            int height = heights[i];
            if (height == h) return i;
        }
        return -1;
    }
}
