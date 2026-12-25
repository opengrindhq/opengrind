class Solution {
    public int cheapestOrderedRoundTrip(int[] departureCosts, int[] returnCosts) {
        int n = departureCosts.length;
        if (n < 2) return -1;
        int cheapestDeparture = departureCosts[0];
        int best = cheapestDeparture + returnCosts[1];
        for (int j = 1; j < n; j++) {
            int total = cheapestDeparture + returnCosts[j];
            best = Math.min(best, total);
            // Only now may day j be a departure, for later returns.
            cheapestDeparture = Math.min(cheapestDeparture, departureCosts[j]);
        }
        return best;
    }
}
