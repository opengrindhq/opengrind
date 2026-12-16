class Solution {
    public int maxWater(int[] heights) {
        int left = 0, right = heights.length - 1;
        int best = 0;
        while (left < right) {
            int width = right - left;
            int level = Math.min(heights[left], heights[right]); // the shorter wall caps the water
            int water = width * level;
            best = Math.max(best, water);
            // Every tank using the shorter wall with a partner closer in is narrower and no taller.
            if (heights[left] <= heights[right]) {
                left++;
            } else {
                right--;
            }
        }
        return best;
    }
}
