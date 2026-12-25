class Solution {
    public int largestCombination(int[] candidates) {
        // Try every non-empty group of entries, and keep the largest one whose AND is above 0.
        int n = candidates.length;
        double groups = Math.pow(2, n);
        int best = 0;
        for (long mask = 1; mask < groups; mask++) {
            int acc = -1;
            int size = 0;
            for (int i = 0; i < n; i++) {
                if ((mask >> i & 1) == 1) {
                    acc &= candidates[i];
                    size++;
                }
            }
            if (acc > 0 && size > best) best = size;
        }
        return best;
    }
}
