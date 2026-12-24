class Solution {
    public int minPaintCost(int[][] costs) {
        int k = costs[0].length;
        int[] totals = new int[k];  // the least total so far, for each color of the last house painted
        for (int[] row : costs) {
            int[] newTotals = new int[k];
            for (int color = 0; color < k; color++) {
                // Each color looks at every other color of the house before.
                int smallest = Integer.MAX_VALUE;
                for (int other = 0; other < k; other++)
                    if (other != color) smallest = Math.min(smallest, totals[other]);
                int total = row[color] + smallest;
                newTotals[color] = total;
            }
            totals = newTotals;
        }
        int cheapest = Integer.MAX_VALUE;
        for (int total : totals) cheapest = Math.min(cheapest, total);
        return cheapest;
    }
}
