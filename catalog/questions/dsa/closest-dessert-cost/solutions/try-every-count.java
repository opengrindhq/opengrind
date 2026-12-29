class Solution {
    private int best;

    private void choose(int[] toppingCosts, int target, int i, int total) {
        if (i == toppingCosts.length || total >= target) {
            // Every topping is decided, or the target is reached and more toppings only move away from it.
            int bestGap = Math.abs(best - target);
            int gap = Math.abs(total - target);
            // Closest to target first; on a tie, the lower total.
            if (gap < bestGap || (gap == bestGap && total < best)) best = total;
            return;
        }
        int cost = toppingCosts[i];
        for (int count = 0; count <= 2; count++) {
            choose(toppingCosts, target, i + 1, total + count * cost);
        }
    }

    public int closestCost(int[] baseCosts, int[] toppingCosts, int target) {
        best = baseCosts[0];
        for (int base : baseCosts) choose(toppingCosts, target, 0, base);
        return best;
    }
}
