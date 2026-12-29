class Solution {
    public int bestDishType(int[] dishes) {
        Map<Integer, Integer> counts = new HashMap<>();
        int run = 0;
        for (int i = 0; i < dishes.length; i++) {
            int dish = dishes[i];
            // A dish continues a run when it matches its left neighbour.
            run = (i > 0 && dishes[i - 1] == dish) ? run + 1 : 1;
            // In each run, the 1st, 3rd, 5th... dish can be picked.
            if (run % 2 == 1) counts.merge(dish, 1, Integer::sum);
        }

        int best = -1, bestCount = -1;
        for (Map.Entry<Integer, Integer> entry : counts.entrySet()) {
            int kind = entry.getKey(), count = entry.getValue();
            // More picks win. On a tie, the smaller type wins.
            if (count > bestCount || (count == bestCount && kind < best)) {
                best = kind;
                bestCount = count;
            }
        }
        return best;
    }
}
