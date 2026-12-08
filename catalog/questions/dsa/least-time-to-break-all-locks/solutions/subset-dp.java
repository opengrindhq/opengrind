class Solution {
    public int findMinimumTime(int[] strength, int k) {
        int n = strength.length;
        // best[mask]: the least minutes that break exactly the locks in mask.
        int[] best = new int[1 << n];
        Arrays.fill(best, Integer.MAX_VALUE);
        best[0] = 0;
        for (int mask = 0; mask < (1 << n); mask++) {
            if (best[mask] == Integer.MAX_VALUE) continue;
            int factor = 1 + Integer.bitCount(mask) * k;
            for (int i = 0; i < n; i++) {
                if ((mask >> i & 1) == 1) continue;
                int minutes = (strength[i] + factor - 1) / factor;  // rounded up
                int next = mask | 1 << i;
                best[next] = Math.min(best[next], best[mask] + minutes);
            }
        }
        return best[(1 << n) - 1];
    }
}
