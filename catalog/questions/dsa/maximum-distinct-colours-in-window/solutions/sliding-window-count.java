class Solution {
    public int maxDistinctColours(int[] colours, int k) {
        Map<Integer, Integer> counts = new HashMap<>();
        int best = 0;
        for (int i = 0; i < colours.length; i++) {
            counts.merge(colours[i], 1, Integer::sum);
            if (i >= k) {
                int old = colours[i - k];
                if (counts.merge(old, -1, Integer::sum) == 0) counts.remove(old);
            }
            if (i >= k - 1) best = Math.max(best, Math.min(k, counts.size() + 1));
        }
        return best;
    }
}
