class Solution {
    public int largestCombination(int[] candidates) {
        int best = 0;
        // Every value is at most 10^7, which needs bits 0 to 23.
        for (int bit = 0; bit < 24; bit++) {
            int count = 0;
            for (int x : candidates) {
                if (((x >> bit) & 1) == 1) count++;
            }
            best = Math.max(best, count);
        }
        return best;
    }
}
