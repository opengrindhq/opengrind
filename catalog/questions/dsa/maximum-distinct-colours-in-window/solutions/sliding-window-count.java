class Solution {
    public int maxDistinctColours(int[] colours, int k) {
        Map<Integer, Integer> counts = new HashMap<>();  // each colour in the run -> how many balls have it
        int best = 0;
        for (int i = 0; i < colours.length; i++) {
            int colour = colours[i];
            counts.merge(colour, 1, Integer::sum);
            if (i >= k) {
                int gone = i - k;  // the ball that leaves the run
                int old = colours[gone];
                counts.merge(old, -1, Integer::sum);
                if (counts.get(old) == 0) counts.remove(old);  // the last ball of this colour left
            }
            if (i >= k - 1) {
                int distinct = counts.size();
                int reach = Math.min(k, distinct + 1);
                best = Math.max(best, reach);
            }
        }
        return best;
    }
}
