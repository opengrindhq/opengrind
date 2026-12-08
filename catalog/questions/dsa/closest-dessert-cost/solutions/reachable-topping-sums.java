class Solution {
    public int closestCost(int[] baseCosts, int[] toppingCosts, int target) {
        // The closest single base is d away from target. A topping total past target + d
        // is strictly worse than that base, so the table stops there.
        int d = Integer.MAX_VALUE;
        for (int b : baseCosts) d = Math.min(d, Math.abs(b - target));
        int cap = target + d;
        boolean[] reach = new boolean[cap + 1];
        reach[0] = true;
        for (int c : toppingCosts) {
            boolean[] next = new boolean[cap + 1];
            for (int x = 0; x <= cap; x++) {
                if (!reach[x]) continue;
                for (int j = 0; j <= 2; j++) {
                    int y = x + j * c;
                    if (y <= cap) next[y] = true;
                }
            }
            reach = next;
        }
        int best = -1;
        for (int b : baseCosts) {
            for (int t = 0; t <= cap; t++) {
                if (!reach[t]) continue;
                int total = b + t;
                // Closest to target first; on a tie, the lower total.
                if (best < 0 || Math.abs(total - target) < Math.abs(best - target)
                        || (Math.abs(total - target) == Math.abs(best - target) && total < best)) {
                    best = total;
                }
            }
        }
        return best;
    }
}
