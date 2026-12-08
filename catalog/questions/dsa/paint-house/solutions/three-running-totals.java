class Solution {
    public int minPaintCost(int[][] costs) {
        int red = costs[0][0], blue = costs[0][1], green = costs[0][2];
        for (int i = 1; i < costs.length; i++) {
            int r = costs[i][0] + Math.min(blue, green);
            int b = costs[i][1] + Math.min(red, green);
            int g = costs[i][2] + Math.min(red, blue);
            red = r;
            blue = b;
            green = g;
        }
        return Math.min(red, Math.min(blue, green));
    }
}
