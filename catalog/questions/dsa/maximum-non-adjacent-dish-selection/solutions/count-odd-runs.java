class Solution {
    public int bestDishType(int[] dishes) {
        Map<Integer, Integer> counts = new HashMap<>();
        int run = 0;
        for (int i = 0; i < dishes.length; i++) {
            run = (i > 0 && dishes[i - 1] == dishes[i]) ? run + 1 : 1;
            if (run % 2 == 1) counts.merge(dishes[i], 1, Integer::sum);
        }
        int best = -1, bestCount = -1;
        for (Map.Entry<Integer, Integer> e : counts.entrySet()) {
            int d = e.getKey(), c = e.getValue();
            if (c > bestCount || (c == bestCount && d < best)) {
                best = d;
                bestCount = c;
            }
        }
        return best;
    }
}
