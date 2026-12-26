class Solution {
    public int minTotalDistance(int[][] workers, int[][] bikes) {
        int n = workers.length, m = bikes.length;
        // best[mask] is the least total for giving the first popcount(mask) workers exactly the bikes in mask.
        // -1 marks a mask that no assignment reaches.
        int[] best = new int[1 << m];
        Arrays.fill(best, -1);
        best[0] = 0;
        int answer = -1;
        for (int mask = 0; mask < (1 << m); mask++) {
            if (best[mask] < 0) continue;
            int k = Integer.bitCount(mask);
            if (k == n) {
                if (answer < 0 || best[mask] < answer) answer = best[mask];
                continue;
            }
            int wx = workers[k][0], wy = workers[k][1];
            for (int j = 0; j < m; j++) {
                if ((mask >> j & 1) == 1) continue;
                int distance = Math.abs(wx - bikes[j][0]) + Math.abs(wy - bikes[j][1]);
                int cost = best[mask] + distance;
                int nxt = mask | (1 << j);
                int kept = best[nxt] < 0 ? cost : Math.min(best[nxt], cost);
                best[nxt] = kept;
            }
        }
        return answer;
    }
}
