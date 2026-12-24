class Solution {
    public int deleteAndEarn(int[] nums) {
        int top = 0;
        for (int x : nums) top = Math.max(top, x);
        int[] points = new int[top + 1];
        for (int x : nums) points[x] += x;
        // The best totals from the values up to two back, and up to one back.
        int twoBack = 0, oneBack = 0;
        for (int v = 1; v <= top; v++) {
            int take = twoBack + points[v];  // taking v rules out v - 1
            int skip = oneBack;
            twoBack = oneBack;
            oneBack = Math.max(take, skip);
        }
        return oneBack;
    }
}
