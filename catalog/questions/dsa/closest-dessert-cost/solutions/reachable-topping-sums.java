class Solution {
    public int closestCost(int[] baseCosts, int[] toppingCosts, int target) {
        // The closest single base is d away from target. A topping sum past target + d makes a
        // dessert strictly worse than that base, so the table stops there.
        int d = Integer.MAX_VALUE;
        for (int base : baseCosts) d = Math.min(d, Math.abs(base - target));
        int cap = target + d;
        boolean[] reach = new boolean[cap + 1]; // reach[x]: the toppings so far can add up to exactly x
        reach[0] = true;
        for (int i = 0; i < toppingCosts.length; i++) {
            int cost = toppingCosts[i];
            boolean[] after = new boolean[cap + 1];
            for (int x = 0; x <= cap; x++) {
                if (!reach[x]) continue;
                for (int count = 0; count <= 2; count++) {
                    int y = x + count * cost;
                    if (y <= cap) after[y] = true;
                }
            }
            reach = after;
        }
        int best = baseCosts[0];
        for (int base : baseCosts) {
            for (int x = 0; x <= cap; x++) {
                if (!reach[x]) continue;
                int total = base + x;
                int bestGap = Math.abs(best - target);
                int gap = Math.abs(total - target);
                // Closest to target first; on a tie, the lower total.
                if (gap < bestGap || (gap == bestGap && total < best)) best = total;
            }
        }
        return best;
    }
}
