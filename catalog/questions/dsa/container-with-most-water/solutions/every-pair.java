class Solution {
    public int maxWater(int[] heights) {
        int best = 0;
        int n = heights.length;
        for (int left = 0; left < n; left++) {
            for (int right = left + 1; right < n; right++) {
                best = Math.max(best, (right - left) * Math.min(heights[left], heights[right]));
            }
        }
        return best;
    }
}
