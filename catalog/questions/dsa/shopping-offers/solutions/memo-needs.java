class Solution {
    public int shoppingOffers(int[] price, int[][] special, int[] needs) {
        return cheapest(price, special, needs, new HashMap<>());
    }

    private int cheapest(int[] price, int[][] special, int[] left, Map<String, Integer> cache) {
        String key = Arrays.toString(left);
        Integer known = cache.get(key);
        if (known != null) return known;
        int n = price.length;
        int best = 0;
        for (int i = 0; i < n; i++) best += price[i] * left[i];
        for (int[] offer : special) {
            boolean fits = true;
            for (int i = 0; i < n; i++) {
                if (left[i] < offer[i]) { fits = false; break; }
            }
            if (!fits) continue;
            int[] rest = new int[n];
            for (int i = 0; i < n; i++) rest[i] = left[i] - offer[i];
            best = Math.min(best, offer[n] + cheapest(price, special, rest, cache));
        }
        cache.put(key, best);
        return best;
    }
}
