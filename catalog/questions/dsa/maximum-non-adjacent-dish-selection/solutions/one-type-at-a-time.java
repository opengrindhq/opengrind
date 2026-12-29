class Solution {
    public int bestDishType(int[] dishes) {
        TreeSet<Integer> kinds = new TreeSet<>();
        for (int dish : dishes) kinds.add(dish);

        int best = -1, bestPicks = 0;
        // Smaller types come first, so a later type must do strictly better to win.
        for (int kind : kinds) {
            int[] picked = new int[dishes.length];
            int picks = 0;
            for (int i = 0; i < dishes.length; i++) {
                // Pick this dish unless its left neighbour was just picked.
                if (dishes[i] == kind && (i == 0 || picked[i - 1] == 0)) {
                    picked[i] = 1;
                    picks++;
                }
            }
            if (picks > bestPicks) {
                best = kind;
                bestPicks = picks;
            }
        }
        return best;
    }
}
