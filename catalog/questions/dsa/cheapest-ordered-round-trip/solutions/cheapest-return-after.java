class Solution {
    public int cheapestOrderedRoundTrip(int[] departureCosts, int[] returnCosts) {
        int n = departureCosts.length;
        if (n < 2) return -1;
        int cheapestReturn = returnCosts[n - 1];
        int best = departureCosts[n - 2] + cheapestReturn;
        for (int i = n - 2; i >= 0; i--) {
            int total = departureCosts[i] + cheapestReturn;
            best = Math.min(best, total);
            // Only now may day i be a return, for earlier departures.
            cheapestReturn = Math.min(cheapestReturn, returnCosts[i]);
        }
        return best;
    }
}
