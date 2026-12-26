class Solution {
    public int shoppingOffers(int[] price, int[][] special, int[] needs) {
        int result = cheapest(price, special, needs);
        return result;
    }

    // Least total for exactly the pieces in `left`.
    private int cheapest(int[] price, int[][] special, int[] left) {
        int n = price.length;
        int singly = 0;
        for (int i = 0; i < n; i++) singly += price[i] * left[i];
        int best = singly;
        for (int[] offer : special) {
            boolean fits = true;
            for (int i = 0; i < n; i++) {
                if (left[i] < offer[i]) { fits = false; break; }
            }
            if (!fits) continue;
            int[] rest = new int[n];
            for (int i = 0; i < n; i++) rest[i] = left[i] - offer[i];
            int after = cheapest(price, special, rest);  // what the pieces still needed cost
            int total = offer[n] + after;
            best = Math.min(best, total);
        }
        return best;
    }
}
