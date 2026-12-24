import java.util.Arrays;

class Solution {
    public int superEggDrop(int k, int n) {
        final int INF = 1000000000;
        // worst[e][f]: fewest drops that always settle f floors with e eggs
        int[][] worst = new int[k + 1][n + 1];
        for (int e = 0; e <= k; e++) {
            Arrays.fill(worst[e], INF);
            worst[e][0] = 0;
        }
        for (int e = 1; e <= k; e++) {
            for (int f = 1; f <= n; f++) {
                int best = INF;
                // Drop from floor x: x - 1 floors are left if the egg breaks, f - x if it survives.
                for (int x = 1; x <= f; x++) {
                    int ifBreaks = worst[e - 1][x - 1];
                    int ifSurvives = worst[e][f - x];
                    int worse = Math.max(ifBreaks, ifSurvives);
                    best = Math.min(best, worse);
                }
                worst[e][f] = best + 1;
            }
        }
        return worst[k][n];
    }
}
