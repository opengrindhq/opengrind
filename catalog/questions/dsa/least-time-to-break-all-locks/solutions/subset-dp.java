class Solution {
    public int findMinimumTime(int[] strength, int k) {
        int n = strength.length;
        // best[mask]: the least minutes that break exactly the locks in mask.
        int[] best = new int[1 << n];
        Arrays.fill(best, Integer.MAX_VALUE);
        best[0] = 0;
        for (int mask = 0; mask < (1 << n); mask++) {
            if (best[mask] == Integer.MAX_VALUE) continue;
            int broken = Integer.bitCount(mask);
            int factor = 1 + broken * k;
            for (int i = 0; i < n; i++) {
                if ((mask >> i & 1) == 1) continue;
                int nxt = mask | 1 << i;
                int minutes = (strength[i] + factor - 1) / factor;  // rounded up
                int cost = best[mask] + minutes;
                best[nxt] = Math.min(best[nxt], cost);
            }
        }
        return best[(1 << n) - 1];
    }
}
