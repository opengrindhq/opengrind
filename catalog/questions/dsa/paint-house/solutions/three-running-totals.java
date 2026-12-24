class Solution {
    public int minPaintCost(int[][] costs) {
        // The least total so far with the current house in each colour.
        int red = costs[0][0], blue = costs[0][1], green = costs[0][2];
        for (int i = 1; i < costs.length; i++) {
            // Work out all three before replacing any: each one reads the old totals.
            int smaller = Math.min(blue, green);
            int newRed = costs[i][0] + smaller;
            smaller = Math.min(red, green);
            int newBlue = costs[i][1] + smaller;
            smaller = Math.min(red, blue);
            int newGreen = costs[i][2] + smaller;
            red = newRed;
            blue = newBlue;
            green = newGreen;
        }
        int cheapest = Math.min(red, Math.min(blue, green));
        return cheapest;
    }
}
