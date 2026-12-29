class Solution {
    public long maxSubarrays(int n, int[][] conflictingPairs) {
        int p = conflictingPairs.length;
        long best = 0;
        for (int skip = 0; skip < p; skip++) {
            // With end r, the starts 1 to blocked[r] are blocked.
            int[] blocked = new int[n + 1];
            for (int idx = 0; idx < p; idx++) {
                if (idx == skip) continue;
                int a = conflictingPairs[idx][0], b = conflictingPairs[idx][1];
                blocked[Math.max(a, b)] = Math.max(blocked[Math.max(a, b)], Math.min(a, b));
            }
            long total = 0;
            for (int r = 1; r <= n; r++) {
                // A pair complete at an earlier end is still complete at this one.
                blocked[r] = Math.max(blocked[r], blocked[r - 1]);
                total += r - blocked[r];
            }
            best = Math.max(best, total);
        }
        return best;
    }
}
