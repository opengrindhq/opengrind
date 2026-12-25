class Solution {
    public int cheapestOrderedRoundTrip(int[] departureCosts, int[] returnCosts) {
        int n = departureCosts.length;
        if (n < 2) return -1;
        int best = Integer.MAX_VALUE;
        for (int i = 0; i < n; i++) {
            for (int j = i + 1; j < n; j++) {
                int total = departureCosts[i] + returnCosts[j];
                if (total < best) best = total;
            }
        }
        return best;
    }
}
