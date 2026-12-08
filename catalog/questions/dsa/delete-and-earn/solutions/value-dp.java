class Solution {
    public int deleteAndEarn(int[] nums) {
        int top = 0;
        for (int x : nums) top = Math.max(top, x);
        int[] points = new int[top + 1];
        for (int x : nums) points[x] += x;
        int twoBack = 0, oneBack = 0;
        for (int v = 1; v <= top; v++) {
            int next = Math.max(oneBack, twoBack + points[v]);
            twoBack = oneBack;
            oneBack = next;
        }
        return oneBack;
    }
}
