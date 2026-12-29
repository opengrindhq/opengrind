class Solution {
    public long maximumBeauty(int[] flowers, long newFlowers, int target, int full, int partial) {
        int[] sorted = flowers.clone();
        Arrays.sort(sorted);
        int n = sorted.length;
        if (sorted[0] >= target) return (long) n * full;
        long best = 0;
        for (int c = 0; c <= n; c++) {
            int rest = n - c; // the smallest gardens stay incomplete
            long costComplete = 0;
            for (int i = rest; i < n; i++) costComplete += Math.max(0, target - sorted[i]);
            if (costComplete > newFlowers) break;
            if (c == n) {
                long score = (long) n * full;
                best = Math.max(best, score);
                break;
            }
            long budget = newFlowers - costComplete;
            int level = sorted[0];
            while (level + 1 < target) {
                // Add up what lifting every garden below level + 1 costs.
                long cost = 0;
                for (int i = 0; i < rest; i++) cost += Math.max(0, level + 1 - sorted[i]);
                if (cost > budget) break;
                level++;
            }
            long score = (long) c * full + (long) level * partial;
            best = Math.max(best, score);
        }
        return best;
    }
}
